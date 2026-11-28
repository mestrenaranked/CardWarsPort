using UnityEngine;

public class NcBillboard : NcEffectBehaviour
{
	public enum AXIS_TYPE
	{
		AXIS_FORWARD,
		AXIS_BACK,
		AXIS_RIGHT,
		AXIS_LEFT,
		AXIS_UP,
		AXIS_DOWN
	}

	public enum ROTATION
	{
		NONE,
		RND,
		ROTATE
	}

	public enum AXIS
	{
		X,
		Y,
		Z
	}

	public bool m_bCameraLookAt;

	public bool m_bFixedObjectUp;

	public bool m_bFixedStand;

	public AXIS_TYPE m_FrontAxis;

	public ROTATION m_RatationMode;

	public AXIS m_RatationAxis = AXIS.Z;

	public float m_fRotationValue = 180f;

	protected float m_fRndValue;

	protected float m_fTotalRotationValue;

	protected Quaternion m_qOiginal;

	private void Awake()
	{
	}

	private void OnEnable()
	{
		UpdateBillboard();
	}

	public void UpdateBillboard()
	{
		m_fRndValue = Random.Range(0f, 360f);
		if (enabled)
		{
			Update();
		}
	}

	private void Start()
	{
		m_qOiginal = transform.rotation;
	}

	private void Update()
	{
		if (!(Camera.main == null))
		{
			Vector3 worldUp = (m_bFixedObjectUp ? transform.up : (Camera.main.transform.rotation * Vector3.up));
			if (m_bCameraLookAt)
			{
				transform.LookAt(Camera.main.transform, worldUp);
			}
			else
			{
				transform.LookAt(transform.position + Camera.main.transform.rotation * Vector3.back, worldUp);
			}
			switch (m_FrontAxis)
			{
			case AXIS_TYPE.AXIS_BACK:
				transform.Rotate(transform.up, 180f, Space.World);
				break;
			case AXIS_TYPE.AXIS_RIGHT:
				transform.Rotate(transform.up, 270f, Space.World);
				break;
			case AXIS_TYPE.AXIS_LEFT:
				transform.Rotate(transform.up, 90f, Space.World);
				break;
			case AXIS_TYPE.AXIS_UP:
				transform.Rotate(transform.right, 90f, Space.World);
				break;
			case AXIS_TYPE.AXIS_DOWN:
				transform.Rotate(transform.right, 270f, Space.World);
				break;
			}
			if (m_bFixedStand)
			{
				transform.rotation = Quaternion.Euler(new Vector3(0f, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z));
			}
			if (m_RatationMode == ROTATION.RND)
			{
				transform.localRotation *= Quaternion.Euler((m_RatationAxis == AXIS.X) ? m_fRndValue : 0f, (m_RatationAxis == AXIS.Y) ? m_fRndValue : 0f, (m_RatationAxis == AXIS.Z) ? m_fRndValue : 0f);
			}
			if (m_RatationMode == ROTATION.ROTATE)
			{
				float num = m_fTotalRotationValue + NcEffectBehaviour.GetEngineDeltaTime() * m_fRotationValue;
				transform.Rotate((m_RatationAxis == AXIS.X) ? num : 0f, (m_RatationAxis == AXIS.Y) ? num : 0f, (m_RatationAxis == AXIS.Z) ? num : 0f, Space.Self);
				m_fTotalRotationValue = num;
			}
		}
	}
}
