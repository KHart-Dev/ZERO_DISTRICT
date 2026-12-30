using Nexus.Managed;
using System;
using System.ComponentModel;
using System.Numerics;

namespace NexusGameScripts.MManagedGameplay;

[ScriptType("ManagedGameplay.behaviours.OrbitRotate")]
public sealed class OrbitRotate : ScriptBehaviour
{
    //===================================================
    // Property

    //カメラの回転速度
    [Expose(Id = "Sensitivity")]
    public float Sensitivity{get;set;} = 5.0f;

    // 注視対象
    [Expose(Id = "Target")]
    public EntityReference Target{get;set;}
   
    // 注視点からカメラまでの距離
    [Expose(Id = "Distance")]
    public float Distance{get;set;}=10.0f;

    // 注視点の高さ
    [Expose(Id = "Height")]
    public float Height {get;set;} = 1.5f;

    // 注視点への追従速度
    [Expose(Id = "FollowSpeed")]
    public float FollowSpeed{get;set;} = 10.0f;
    
    //回転の補完速度
    [Expose(Id = "RotationSpeed")]
    public float RotationSpeed{get;set;}=15.0f;

    // 最小回転角
    [Expose(Id ="MinPitch")]
    public float MinPitch{get;set;} = -80.0f;

    // 最大上下回転角度
    [Expose(Id ="MaxPitch")]
    public float MaxPitch{get;set;}=80.0f;

    // カメラの前方ベクトル
    public Vector3 Foward {get;private set;} = Vector3.UnitZ;


    // 目標回転角度（radian）
    private float TargetYaw;
    private float TargetPitch;

    // 補間後の回転角度（radian）
    private float Yaw;
    private float Pitch;

    // 補間後の注視点
    private Vector3 currentPivot;

    // 初期化フラグ
    private bool isInitialized = false;

    // Initialize ===========================================

    protected override void OnEnable()
    {
        isInitialized = false;
    }

    // Update ===========================================

    protected override void OnUpdate(float deltaTime)
    {
        //============================================================
        // 入力取得
        //============================================================
        var action = World.ReadActions();
        var input = action.Vector2("OrbitRotate");

        //============================================================
        // entity/transformの取得
        //============================================================
        var target = Target.Resolve(World);

        if(target == null)
        {
            isInitialized = false;
            return;
        }

        //============================================================
        // 注視点の追従
        //============================================================
        Vector3 targetPivot = target.WorldPosition + new Vector3(0.0f,Height,0.0f);

        // 初期化がまだされていなければ直接設定
        if(!isInitialized)
        {
            currentPivot = targetPivot;
            
            TargetYaw = Yaw;
            TargetPitch = Pitch;

            isInitialized = true;
        }

        // 補完係数
        float followT = CalculateDamping(FollowSpeed,deltaTime);

        //移動補完
        currentPivot = Vector3.Lerp(currentPivot,targetPivot,followT);

        //==================================================
        // 目標回転角度の更新
        //==================================================
        TargetYaw += input.X * Sensitivity * deltaTime;
        TargetPitch += input.Y * -Sensitivity * deltaTime;

        // 上下回転の制限
        float minPitch = MinPitch * GameMath.Pi / 180.0f;
        float maxPitch = MaxPitch * GameMath.Pi / 180.0f;

        // 最小値と最大値の逆転を防止
        float lowerPitch = Math.Min(minPitch, maxPitch);
        float upperPitch = Math.Max(minPitch, maxPitch);

        // 真上・真下への回転を防止
        float pitchLimit = 89.0f * GameMath.Pi / 180.0f;

        lowerPitch = GameMath.Clamp(
            lowerPitch, -pitchLimit, pitchLimit
        );

        upperPitch = GameMath.Clamp(
            upperPitch, -pitchLimit, pitchLimit
        );

        TargetPitch = GameMath.Clamp(
            TargetPitch,
            lowerPitch,
            upperPitch
        );

        //==================================================
        // 回転角度の補間
        //==================================================
        float rotateT = CalculateDamping(RotationSpeed,deltaTime);

        // 補完
        Yaw = GameMath.Lerp(Yaw,TargetYaw,rotateT);
        Pitch = GameMath.Lerp(Pitch,TargetPitch,rotateT);

                // 実際の回転角度も制限
        Pitch = GameMath.Clamp(
            Pitch,
            lowerPitch,
            upperPitch
        );

        // Yawの増加による精度低下を防止
        NormalizeYaw();

       //回転quaternion
        Quaternion rotation = Quaternion.CreateFromYawPitchRoll(Yaw,Pitch,0.0f);

        //==================================================
        // カメラ座標の計算
        //==================================================
        // 後方ベクトル
        Vector3 offset = new Vector3 (0.0f,0.0f,-Math.Max(Distance,0.01f));
        //オフセット分回転
        Vector3 rotatedOffset = Vector3.Transform(offset,rotation);

        //理想的なカメラ座標
        Vector3 idealPosition = currentPivot + rotatedOffset;

        //最終的なカメラ座標
        Local.Position = idealPosition;

        //==================================================
        // カメラ無期刑さん
        //==================================================
        Vector3 lookDirection = currentPivot -idealPosition;

        //ゼロベクトルを防ぐ
        if(lookDirection.LengthSquared()>0.000001f)
        {
            Foward = Vector3.Normalize(lookDirection);
        }


        Local.Rotation = GameMath.LookRotation(Foward,Vector3.UnitY);
       }

    // Private Method =====================================//
    /// <summary>
    /// 指数補完の補完係数を計算
    /// </summary>
    /// <param name="speed"></param>
    /// <param name="deltaTime"></param>
    /// <returns></returns>
    private static float CalculateDamping(float speed, float deltaTime)
    {
        speed = Math.Max(speed,0.0f);
        deltaTime = Math.Max(deltaTime,0.0f);

        return 1.0f - (float)Math.Exp(-speed*deltaTime);
    }


    /// <summary>
    /// 目標角度の差を維持したままYawの値が増え続けることを防止
    /// </summary>
    private void NormalizeYaw()
    {
        float twoPi = GameMath.Pi * 2.0f;

        if(Math.Abs(TargetYaw) >= twoPi)
        {
            float correction = (float)Math.Truncate(TargetYaw / twoPi)*twoPi;
            TargetYaw -= correction;
            Yaw -= correction;
        }
    }
}