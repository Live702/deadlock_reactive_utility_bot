using System.Numerics;
namespace MetaBot.Model;
// Scalar copies only. Neither desired command angles nor this raw native sample
// alone proves a sustained at-target interval.
public readonly record struct Combat028AimSample(Vector3 EyePosition,Vector3 EyeAngles,Vector3 Position,Vector3 Velocity,Vector3 AdmittedTargetPosition,float? Radius=null,string RadiusSource="unknown",float? WeaponRange=null,uint? MeleeAttackType=null);
