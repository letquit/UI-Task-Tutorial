using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// 控制金币收集逻辑的类。负责生成金币、移动金币到指定位置，并更新金币数量显示。
/// </summary>
public class CollectingCoin : MonoBehaviour
{
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private Transform coinParent;
    [SerializeField] private Transform spawnLocation;
    [SerializeField] private Transform endPosition;

    [SerializeField] private TextMeshProUGUI _coinText;
    
    [SerializeField] private float duration;
    
    [SerializeField] private int coinAmount;
    
    [SerializeField] private float minX;
    [SerializeField] private float maxX;
    [SerializeField] private float minY;
    [SerializeField] private float maxY;

    private List<GameObject> coins = new List<GameObject>();

    private Tween coinReactionTween;

    private int coin;
    
    private void Start()
    {
        
    }

    /// <summary>
    /// 收集金币的主要方法。首先清除已有的金币，然后在随机位置生成新的金币，
    /// 并依次将它们移动到目标位置，同时更新金币计数。
    /// </summary>
    [Button()]
    private async void CollectCoins()
    {
        // 重置
        SetCoin(0);
        for (int i = 0; i < coins.Count; i++)
        {
            Destroy(coins[i]);
        }
        coins.Clear();
        
        // 在随机位置生成金币
        List<UniTask> spawnCoinTaskList = new List<UniTask>();
        for (int i = 0; i < coinAmount; i++)
        {
            GameObject coinInstance = Instantiate(coinPrefab, coinParent);
            float xPosition = spawnLocation.position.x + Random.Range(minX, maxX);
            float yPosition = spawnLocation.position.y + Random.Range(minY, maxY);
            
            coinInstance.transform.position = new Vector3(xPosition, yPosition);
            spawnCoinTaskList.Add(coinInstance.transform.DOPunchPosition(new Vector3(0f, 30f, 0f), Random.Range(0, 1f)).SetEase(Ease.InOutElastic)
                .ToUniTask());
            coins.Add(coinInstance);
            await UniTask.Delay(TimeSpan.FromSeconds(0.01f));
        }
        
        await UniTask.WhenAll(spawnCoinTaskList);

        await MoveCoinsTask();
    }

    /// <summary>
    /// 设置当前金币数量并更新UI文本显示。
    /// </summary>
    /// <param name="value">要设置的金币数量</param>
    private void SetCoin(int value)
    {
        coin = value;
        _coinText.text = coin.ToString("N0");;
    }

    /// <summary>
    /// 启动所有金币向目标位置移动的任务。
    /// </summary>
    /// <returns>表示所有金币移动完成的异步任务</returns>
    private async UniTask MoveCoinsTask()
    {
        List<UniTask> moveCoinTask = new List<UniTask>();
        
        // 将金币移动到金钱状态栏
        for (int i = coins.Count - 1; i >= 0; i--)
        {
            moveCoinTask.Add(MoveCoinTask(coins[i]));
            await UniTask.Delay(TimeSpan.FromSeconds(0.05f));
        }
    }

    /// <summary>
    /// 移动单个金币到目标位置，并在完成后销毁该金币对象。
    /// </summary>
    /// <param name="coinInstance">需要移动的金币游戏对象</param>
    /// <returns>表示金币移动和销毁完成的异步任务</returns>
    private async UniTask MoveCoinTask(GameObject coinInstance)
    {
        await coinInstance.transform.DOMove(endPosition.position, duration).SetEase(Ease.InBack).ToUniTask();
        
        GameObject temp = coinInstance;
        coins.Remove(coinInstance);
        Destroy(temp);
        
        await ReactToCollectionCoin();
        SetCoin(coin + 1);
    }

    /// <summary>
    /// 当金币被收集时，对目标位置进行缩放动画反馈。
    /// </summary>
    /// <returns>表示动画完成的异步任务</returns>
    private async UniTask ReactToCollectionCoin()
    {
        if (coinReactionTween == null)
        {
            coinReactionTween = endPosition.DOPunchScale(new Vector3(0.5f, 0.5f, 0), 0.1f).SetEase(Ease.InOutElastic);
            await coinReactionTween.ToUniTask();
            coinReactionTween = null;
        }
    
    }
}
