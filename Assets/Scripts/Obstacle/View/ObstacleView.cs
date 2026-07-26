using UnityEngine;

/// <summary>
/// Obstacle verisini (Model) dinleyen ve sahnede gösteren görsel bileşen.
/// </summary>
public class ObstacleView : GridObjectView<Obstacle>
{
    // Temel GridObjectView mantığı bizim için pozisyonlamayı otomatik halledecek.
    // Eğer ileride "engel kırılma efekti" eklemek istersek, o fonksiyonları buraya yazacağız.
}