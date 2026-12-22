using Nexus.Managed;
using System.Data.Common;
using System.Numerics;

namespace NexusGameScripts.MManagedGameplay;

// エディタで関連付けたEntityに対するゲーム処理です。クラス名とファイル名は揃えてください。
// ScriptTypeのIDは保存済みシーンとの関連付けに使います。名前を変える場合もIDは維持します。
[ScriptType("ManagedGameplay.behaviours.PlayerMove")]
public sealed class PlayerMove : ScriptBehaviour
{
    [Header("Basic")]
    [Expose(Id = "moveSpeed")]
    public float MoveSpeed{get;set;} = 5.0f;

    [Expose(Id = "SprintSpeedRaito")]
    public float SprintSpeedRaito{get;set;} = 1.5f;

    protected override void OnUpdate(float deltaTime)
    {
        // 入力を読み込む
        var actions = World.ReadActions();
        var movement = actions.Vector2("PlayerMove");

        if (!Entity.TryGetTransform(out var transform))
        {
            return;
        }

        // 斜め入力の速度を抑え、スティックの弱い入力は維持する。
        var direction = movement.LengthSquared() > 1f
            ? Vector2.Normalize(movement)
            : movement;

        // アニメーションの速度を更新
        // *moveをしているときは、アニメーションの速度を更新する
        MoveAnimationTransition(Entity, MoveSpeed * direction);

        // 移動量が0なら処理を終了
        if (movement == Vector2.Zero)
        {
            return;
        }

        // 移動
        transform.Translation.X += direction.X * MoveSpeed * deltaTime;
        transform.Translation.Z += direction.Y * MoveSpeed * deltaTime;

        // 回転
        transform.Rotation = GameMath.LookRotation(new Vector3(-direction.X,0,-direction.Y));

        Entity.Transform = transform;
    }

    // 速度によってアニメーションを更新
    private void MoveAnimationTransition(Entity entity,Vector2 speed)
    {
        if(entity.TryGetComponent<SkeletalAnimation>(out var animation))
        {
            animation.SetFloat("Speed", speed.Length());
            Debug.Log($"Speed: {speed.Length()}");
        }
    }

}
