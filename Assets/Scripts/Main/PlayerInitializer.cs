using Assets.Scripts.Extenisions;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInitializer : MonoBehaviour
{
    [SerializeField] private PlayerController _playerPrefab;
    [SerializeField] private CameraHolder _cameraPrefab;
    [SerializeField] private HandController _leftHandControllerPrefab;
    [SerializeField] private HandController _rightHandControllerPrefab;
    [SerializeField] private Sprite _leftHand;
    [SerializeField] private Sprite _rightHand;

    private PlayerController _player;

    public void Initialize(PlayerData data, Vector3? startPosition = null)
    {
        _player = Instantiate(_playerPrefab);

        var sceneService = ServiceLocator.Instance.GetService<SceneService>();

        if (startPosition.HasValue)
            _player.SetPosition(startPosition.Value);

        if (sceneService.HasPreviousScene())
        {
            var previousScene = sceneService.PreviousSceneName;
            var sceneData = FindAnyObjectByType<SceneData>();
            if (sceneData == null) return;

            var enterPoint = sceneData.GetTransitionPoint(previousScene);
            if (enterPoint == Vector3.zero) return;
            _player.SetPosition(enterPoint);
        }

        var camera = Instantiate(_cameraPrefab);

        var leftController = Instantiate(_leftHandControllerPrefab);
        var rightController = Instantiate(_rightHandControllerPrefab);

        var inventory = ServiceLocator.Instance.GetService<InventoryController>();

        var leftSlot = inventory.Inventory.GetHandSlot(leftController.CurrentHandType.ToString());
        var rightSlot = inventory.Inventory.GetHandSlot(rightController.CurrentHandType.ToString());
        
        inventory.ClearOldHandSlots();

        leftController.GetComponent<HandSlot>().Initialize(leftController, inventory, leftSlot?.Item, leftSlot?.InstanceId);
        rightController.GetComponent<HandSlot>().Initialize(rightController, inventory, rightSlot?.Item, rightSlot?.InstanceId);

        camera.Initialize(_player.CameraTransform, _player.BodyTransform, _player.ModelTransform);

        _player.Load(data,
        new BobbingTransforms
        {
            CameraHandlerTransform = camera.transform,
            CameraTransform = camera.Camera.transform
        },
        new List<HandController> { leftController, rightController });

        var handler = ServiceLocator.Instance.GetService<CameraHandler>();
        handler.SetHolder(camera);

        var player = _player.GetComponent<Player>();

        leftController.Initialize(camera.LeftHandTransform, handler, player);
        rightController.Initialize(camera.RightHandTransform, handler, player);
    }

    public void Save(ref PlayerData data, ref Vector3Serialize playerPosition)
    {
        playerPosition = _player.BodyTransform.position.ToSerializable();
        _player.Save(ref data);
    }
}
