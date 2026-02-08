using UnityEngine;
using UnityEngine.Assertions;

/// <summary>
/// ホッケーのプレイヤーを表すクラス
/// 人間のプレイヤーと AI プレイヤーは区別しない。Mallet を操作する概念として実装
/// </summary>
public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _malletObject;
    [SerializeField] private GameObject _controllerObject;
    
    private IPlayerController _currentController;
    private IMallet _mallet;

    private void Awake()
    {
        _mallet = _malletObject.GetComponent<IMallet>();
        Assert.IsNotNull(_mallet, $"{nameof(IMallet)} component not found on malletObject");
        
        _currentController = _controllerObject.GetComponent<IPlayerController>();
        Assert.IsNotNull(_currentController, $"{nameof(IPlayerController)} component not found on controllerObject");
        
        _currentController.SetMallet(_mallet);
    }
}
