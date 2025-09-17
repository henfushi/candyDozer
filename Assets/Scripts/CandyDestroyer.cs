using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class CandyDestroyer : MonoBehaviour
{
    public CandyManager candyManager;
    public int reward;
    public GameObject effectPrefab;
    public Vector3 effectrotation;


    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Candy"))
        {
            //指定数だけCandyのストックを増やす
            candyManager.AddCandy(reward);

            //オブジェクトの削除
            Destroy(other.gameObject);

            if (effectPrefab != null)
            {
                //Candyのポジションにエフェクトを生成
                Instantiate(
                    effectPrefab,
                    other.transform.position,
                    Quaternion.Euler(effectrotation)
                );
            }
        }
    }
   
}
