using UnityEngine;

public class Pusher : MonoBehaviour
{
    Vector3 startPositon;

    public float amplitude;　
    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPositon = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        //変位を計算
        float z = amplitude * Mathf.Sin(Time.time * speed);

        //zを変位させたポジションに再設定
        transform.localPosition = startPositon + new Vector3(0, 0, z);
    }
}
