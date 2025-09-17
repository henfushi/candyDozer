using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;
using System.Net;
using TMPro;

public class CandyManager : MonoBehaviour
{
    const int DefaultCandyAmount = 30;
    const int RecoverySeconds = 10;

    //現在のキャンディのストック数
    public int candy = DefaultCandyAmount;
    //ストック回復までの残り秒数
    int counter;

    public TextMeshProUGUI amountText;

    public void ConsumeCandy()
    {
        if (candy > 0) candy--;
    }

    public int GetCandyAmount()
    {
        return candy;
    }

    public void AddCandy(int amount)
    {
        candy += amount;
    }

    void DrawAmount()
    {



        //キャンディのストック数を表示
        string label = "Candy : " + candy;

        //回復カウントしているときだけ秒数を表示
        if (counter > 0) label = label + "(" + counter + "s)";
        amountText.text = label;

        
    }

    void Update()
    {
        //キャンディのストックがデフォルトより少なく、
        //回復カウントをしていないときにカウントをスタートさせる
        if (candy < DefaultCandyAmount && counter <= 0)
        {
            StartCoroutine(RecoverCandy());
        }
        DrawAmount();
    }

    IEnumerator RecoverCandy()
    {
        counter = RecoverySeconds;

        //１秒ずつカウントを進める
        while (counter > 0)
        {
            yield return new WaitForSeconds(1.0f);
            counter--;
        }

        candy++;
    }
    
}
