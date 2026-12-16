using Nexus.Managed;
using System;
using System.Numerics;

namespace NexusGameScripts.MManagedGameplay;

[ScriptType("ManagedGameplay.behaviours.OrbitRotate")]
public sealed class OrbitRotate : ScriptBehaviour
{
    // Property =========================================

    // 回転感度
    [Expose(Id = "sensitivity")]
    public float Sensitivity { get; set; } = 3.0f;

    // 注視対象
    [Expose(Id = "target")]
    public EntityReference Target { get; set; }

    // 注視点の高さ
    [Expose(Id = "height")]
    public float Height { get; set; } = 1.5f;

    // カメラ距離
    [Expose(Id = "distance")]
    public float Distance { get; set; } = 5.0f;

    // 追従速度
    [Expose(Id = "followSpeed")]
    public float FollowSpeed { get; set; } = 10.0f;

    // Member ===========================================

    private float pitch = 0.3f;
    private float yaw = 0.0f;

    private const float MinPitch = -1.2f;
    private const float MaxPitch = 1.2f;

    // Update ===========================================

    protected override void OnUpdate(float deltaTime)
    {
        // 対象Entityの取得
        var targetEntity = Target.Resolve(World);

        if (targetEntity == null)
        {
            return;
        }

        // カメラ自身のTransformを取得
        if (!Entity.TryGetTransform(out var transform))
        {
            return;
        }

        // 入力を取得
        var actions = World.ReadActions();
        var rotateInput = actions.Vector2("OrbitRotate");

        // 回転角度を更新
        yaw += rotateInput.X * Sensitivity * deltaTime;
        pitch += rotateInput.Y * Sensitivity * deltaTime;

        // 垂直回転を制限
        pitch = Math.Max(
            MinPitch,
            Math.Min(MaxPitch, pitch)
        );

        // 注視点を計算
        Vector3 targetPosition = targetEntity.WorldPosition;

        Vector3 targetPivot =
            targetPosition + Vector3.UnitY * Height;

        // 回転を生成
        Quaternion orbitRotation =
            Quaternion.CreateFromYawPitchRoll(
                yaw,
                pitch,
                0.0f
            );

        // オフセットを回転
        Vector3 offset = Vector3.Transform(
            new Vector3(0.0f, 0.0f, -Distance),
            orbitRotation
        );

        // カメラ座標と回転を設定
        transform.Translation = targetPivot + offset;
        transform.Rotation = orbitRotation;

        // Transformを適用
        Entity.Transform = transform;
    }
}