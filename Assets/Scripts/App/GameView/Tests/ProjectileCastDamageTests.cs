using Madbox.App.GameView.Projectile;
using Madbox.Entities;
using ProjectileBehaviour = Madbox.App.GameView.Combat.Projectile;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Madbox.App.GameView.Tests
{
    public sealed class ProjectileCastDamageTests
    {
        [Test]
        public void SetCastDamage_WhenProjectileDataPresent_UpdatesDamageAttributeBase()
        {
            EntityAttribute damageAttr = ScriptableObject.CreateInstance<EntityAttribute>();
            damageAttr.name = "Damage";
            EntityAttribute speedAttr = ScriptableObject.CreateInstance<EntityAttribute>();
            speedAttr.name = "Speed";

            GameObject go = new GameObject("Projectile");
            ProjectileData data = go.AddComponent<ProjectileData>();
            SerializedObject soData = new SerializedObject(data);
            soData.FindProperty("damageAttribute").objectReferenceValue = damageAttr;
            soData.FindProperty("speedAttribute").objectReferenceValue = speedAttr;
            SerializedProperty list = soData.FindProperty("attributeEntries");
            list.arraySize = 2;
            SerializedProperty e0 = list.GetArrayElementAtIndex(0);
            e0.FindPropertyRelative("attribute").objectReferenceValue = damageAttr;
            e0.FindPropertyRelative("baseValue").floatValue = 10f;
            SerializedProperty e1 = list.GetArrayElementAtIndex(1);
            e1.FindPropertyRelative("attribute").objectReferenceValue = speedAttr;
            e1.FindPropertyRelative("baseValue").floatValue = 7f;
            soData.ApplyModifiedPropertiesWithoutUndo();

            ProjectileBehaviour projectile = go.AddComponent<ProjectileBehaviour>();
            SerializedObject soProj = new SerializedObject(projectile);
            soProj.FindProperty("projectileData").objectReferenceValue = data;
            soProj.ApplyModifiedPropertiesWithoutUndo();

            projectile.SetCastDamage(42f);

            Assert.That(data.Damage, Is.EqualTo(42f).Within(0.0001f));

            Object.DestroyImmediate(damageAttr);
            Object.DestroyImmediate(speedAttr);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void SetCastDamage_WhenNoProjectileData_UpdatesSerializedFallback()
        {
            GameObject go = new GameObject("Projectile");
            ProjectileBehaviour projectile = go.AddComponent<ProjectileBehaviour>();
            SerializedObject soProj = new SerializedObject(projectile);
            soProj.FindProperty("damageWhenNoProjectileData").floatValue = 1f;
            soProj.ApplyModifiedPropertiesWithoutUndo();

            projectile.SetCastDamage(9f);

            SerializedObject after = new SerializedObject(projectile);
            Assert.That(after.FindProperty("damageWhenNoProjectileData").floatValue, Is.EqualTo(9f).Within(0.0001f));

            Object.DestroyImmediate(go);
        }
    }
}
