using Godot;
using System;

public partial class Player : CharacterBody2D
{
    // 定义物理参数
    private const float GRAVITY = 9.8f * 60;          // 重力加速度
    private const float SPEED = 100.0f;          // 水平移动速度
    
    // 速度向量
    private Vector2 velocity = Vector2.Zero;

    public override void _PhysicsProcess(double delta)
    {
        if (!IsOnFloor())
        {
        
        velocity.Y += GRAVITY * (float)delta;
    }
    else
    {
        velocity.Y = 0;
    }

        if (IsOnFloor())
        {
            velocity.X = SPEED;
        }
        // 应用速度到角色
        

        Velocity = velocity;
        MoveAndSlide();
    }
}