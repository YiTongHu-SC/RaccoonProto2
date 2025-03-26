//需要时可在此手动开启
//#define FPS_ON

using UnityEngine;

public class FPS : MonoBehaviour
{
#if UNITY_EDITOR || DEVELOPMENT_BUILD || FPS_ON
    /// <summary>
    /// 上一次更新帧率的时间
    /// </summary>
    private float m_lastUpdateShowTime = 0f;
    /// <summary>
    /// 更新显示帧率的时间间隔
    /// </summary>
    private readonly float m_updateTime = 0.05f;
    /// <summary>
    /// 帧数
    /// </summary>
    private int m_frames = 0;
    /// <summary>
    /// 总帧数
    /// </summary>
    private long m_frames_total = 0;
    /// <summary>
    /// 帧间间隔
    /// </summary>
    private float m_frameDeltaTime = 0;
    private float m_FPS = 0;
    private float m_AVG = 0;
    private Rect m_fps, m_dtime, m_avg;
    private GUIStyle m_style = new GUIStyle();
#endif

    void Awake()
    {
        //Application.targetFrameRate = 100;
    }

    void Start()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD || FPS_ON
        m_lastUpdateShowTime = Time.realtimeSinceStartup;
        m_fps = new Rect(0, 0, 40, 40);
        m_avg = new Rect(0, 40, 40, 40);
        m_dtime = new Rect(0, 80, 40, 40);
        m_style.fontSize = 36;
        m_style.normal.textColor = Color.red;
#endif
    }

    void Update()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD || FPS_ON
        m_frames++;
        m_frames_total++;

        var currTime = Time.realtimeSinceStartup;
        if (currTime - m_lastUpdateShowTime >= m_updateTime)
        {
            m_FPS = m_frames / (currTime - m_lastUpdateShowTime);
            m_frameDeltaTime = (currTime - m_lastUpdateShowTime) / m_frames;
            m_AVG = m_frames_total / currTime;
            m_frames = 0;
            m_lastUpdateShowTime = currTime;
            //Debug.Log("FPS: " + m_FPS + "，间隔: " + m_FrameDeltaTime);
        }
#endif
    }

    void OnGUI()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD || FPS_ON
        GUI.Label(m_fps, "FPS: " + m_FPS, m_style);
        GUI.Label(m_avg, "AVG: " + m_AVG, m_style);
        GUI.Label(m_dtime, "间隔: " + m_frameDeltaTime, m_style);
#endif
    }
}
