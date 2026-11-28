using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Text.Json;

// Reads ECMA-335 metadata and CIL. Never loads or executes the target assembly.
public static class ManagedAudit {
 static MetadataReader md;
 static Dictionary<ushort,OpCode> ops;
 static string Name(EntityHandle h) {
  if(h.IsNil) return "nil";
  switch(h.Kind) {
   case HandleKind.TypeDefinition: var t=md.GetTypeDefinition((TypeDefinitionHandle)h); var parent=t.GetDeclaringType(); return parent.IsNil ? (md.GetString(t.Namespace)+"."+md.GetString(t.Name)).TrimStart('.') : Name(parent)+"+"+md.GetString(t.Name);
   case HandleKind.TypeReference: var tr=md.GetTypeReference((TypeReferenceHandle)h); return (md.GetString(tr.Namespace)+"."+md.GetString(tr.Name)).TrimStart('.');
   case HandleKind.MethodDefinition: var m=md.GetMethodDefinition((MethodDefinitionHandle)h); return Name(m.GetDeclaringType())+"::"+md.GetString(m.Name);
   case HandleKind.FieldDefinition: var f=md.GetFieldDefinition((FieldDefinitionHandle)h); return Name(f.GetDeclaringType())+"::"+md.GetString(f.Name);
   case HandleKind.MemberReference: var mr=md.GetMemberReference((MemberReferenceHandle)h); return Name(mr.Parent)+"::"+md.GetString(mr.Name);
   case HandleKind.MethodSpecification: return Name(md.GetMethodSpecification((MethodSpecificationHandle)h).Method)+"<generic>";
   default: return h.Kind+":"+MetadataTokens.GetToken(h).ToString("X8");
  }
 }
 static object Resolve(int token) {
  try { if((token & unchecked((int)0xff000000))==0x70000000) return md.GetUserString(MetadataTokens.UserStringHandle(token & 0x00ffffff)); return Name(MetadataTokens.EntityHandle(token)); }
  catch { return "0x"+token.ToString("X8"); }
 }
 static List<object> Disassemble(byte[] il) {
  var list=new List<object>();
  int p=0;
  while(p<il.Length) {
   int offset=p; ushort code=il[p++]; if(code==0xfe) code=(ushort)(0xfe00|il[p++]);
   if(!ops.TryGetValue(code,out var op)) throw new InvalidDataException("Unknown opcode at "+offset);
   object arg=null;
   switch(op.OperandType) {
    case OperandType.InlineNone: break;
    case OperandType.ShortInlineI: arg=(sbyte)il[p++]; break;
    case OperandType.ShortInlineVar: arg=il[p++]; break;
    case OperandType.InlineVar: arg=BitConverter.ToUInt16(il,p);p+=2;break;
    case OperandType.InlineI: arg=BitConverter.ToInt32(il,p);p+=4;break;
    case OperandType.InlineI8: arg=BitConverter.ToInt64(il,p);p+=8;break;
    case OperandType.ShortInlineR: arg=BitConverter.ToSingle(il,p);p+=4;break;
    case OperandType.InlineR: arg=BitConverter.ToDouble(il,p);p+=8;break;
    case OperandType.ShortInlineBrTarget: arg=p+1+(sbyte)il[p];p++;break;
    case OperandType.InlineBrTarget: arg=p+4+BitConverter.ToInt32(il,p);p+=4;break;
    case OperandType.InlineSwitch: int n=BitConverter.ToInt32(il,p);p+=4;int end=p+4*n;var targets=new int[n];for(int i=0;i<n;i++){targets[i]=end+BitConverter.ToInt32(il,p);p+=4;}arg=targets;break;
    default: arg=Resolve(BitConverter.ToInt32(il,p));p+=4;break;
   }
   list.Add(new {offset,opcode=op.Name,operand=arg});
  }
  return list;
 }
 public static void Run(string path,string output) {
  ops=typeof(OpCodes).GetFields(BindingFlags.Public|BindingFlags.Static).Where(x=>x.FieldType==typeof(OpCode)).Select(x=>(OpCode)x.GetValue(null)).ToDictionary(x=>unchecked((ushort)x.Value));
  using var stream=File.OpenRead(path); using var pe=new PEReader(stream); md=pe.GetMetadataReader();
  var types=new List<object>(); int methods=0,bodies=0,failed=0;
  foreach(var th in md.TypeDefinitions) {
   var td=md.GetTypeDefinition(th);var ml=new List<object>();var fl=new List<object>();
   foreach(var fh in td.GetFields()) {var f=md.GetFieldDefinition(fh);object constant=null;var ch=f.GetDefaultValue();if(!ch.IsNil){var c=md.GetConstant(ch);var b=md.GetBlobBytes(c.Value);constant=new{type=c.TypeCode.ToString(),bytes=Convert.ToHexString(b)};}fl.Add(new{name=md.GetString(f.Name),token=MetadataTokens.GetToken(fh),signature=Convert.ToHexString(md.GetBlobBytes(f.Signature)),constant});}
   foreach(var mh in td.GetMethods()) {
    var m=md.GetMethodDefinition(mh);methods++;List<object> instructions=null;string error=null;object bodyInfo=null;
    if(m.RelativeVirtualAddress!=0) {try{var body=pe.GetMethodBody(m.RelativeVirtualAddress);instructions=Disassemble(body.GetILBytes());bodyInfo=new{ilBytes=body.GetILBytes().Length,maxStack=body.MaxStack,initLocals=body.LocalVariablesInitialized,localSignature=body.LocalSignature.IsNil?null:Convert.ToHexString(md.GetBlobBytes(md.GetStandaloneSignature(body.LocalSignature).Signature)),exceptionRegions=body.ExceptionRegions.Select(e=>new{kind=e.Kind.ToString(),tryOffset=e.TryOffset,tryLength=e.TryLength,handlerOffset=e.HandlerOffset,handlerLength=e.HandlerLength,filterOffset=e.Kind==ExceptionRegionKind.Filter?e.FilterOffset:-1,catchType=e.Kind==ExceptionRegionKind.Catch?Name(e.CatchType):null}).ToArray()};bodies++;}catch(Exception e){error=e.Message;failed++;}}
    ml.Add(new{name=md.GetString(m.Name),token=MetadataTokens.GetToken(mh),rva=m.RelativeVirtualAddress,attributes=m.Attributes.ToString(),signature=Convert.ToHexString(md.GetBlobBytes(m.Signature)),bodyInfo,instructions,error});
   }
   types.Add(new{name=Name(th),token=MetadataTokens.GetToken(th),baseType=Name(td.BaseType),fields=fl,methods=ml});
  }
  var a=md.GetAssemblyDefinition();var refs=md.AssemblyReferences.Select(h=>{var r=md.GetAssemblyReference(h);return new{name=md.GetString(r.Name),version=r.Version.ToString()};}).ToArray();
  var report=new{tool="ManagedAudit (local fallback; NOT REA)",assembly=md.GetString(a.Name),version=a.Version.ToString(),machine=pe.PEHeaders.CoffHeader.Machine.ToString(),metadataVersion=md.MetadataVersion,typeCount=types.Count,methodCount=methods,decodedBodies=bodies,failedBodies=failed,references=refs,types};
  File.WriteAllText(output,JsonSerializer.Serialize(report,new JsonSerializerOptions { NumberHandling=System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals }));
 }
}
