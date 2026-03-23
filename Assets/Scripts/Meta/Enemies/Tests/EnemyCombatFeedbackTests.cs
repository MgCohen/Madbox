using System.Reflection;
using Madbox.Entities;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Madbox.Enemies.Tests
{
    public sealed class EnemyCombatFeedbackTests
    {
        [Test]
        public void LateUpdate_AppliesPlanarKnockback_AfterVelocityOverwrite()
        {
            EntityAttribute maxHp = ScriptableObject.CreateInstance<EntityAttribute>();
            maxHp.name = "MaxHp";

            GameObject root = new GameObject("enemy_feedback_test");
            root.transform.position = Vector3.zero;

            Entity entity = root.AddComponent<Entity>();
            SerializedObject soEntity = new SerializedObject(entity);
            SerializedProperty list = soEntity.FindProperty("attributeEntries");
            list.arraySize = 1;
            SerializedProperty e0 = list.GetArrayElementAtIndex(0);
            e0.FindPropertyRelative("attribute").objectReferenceValue = maxHp;
            e0.FindPropertyRelative("baseValue").floatValue = 10f;
            soEntity.ApplyModifiedPropertiesWithoutUndo();

            Damageable damageable = root.AddComponent<Damageable>();
            SerializedObject soD = new SerializedObject(damageable);
            soD.FindProperty("entity").objectReferenceValue = entity;
            soD.FindProperty("maxHpAttribute").objectReferenceValue = maxHp;
            soD.FindProperty("resetHealthInAwake").boolValue = false;
            soD.ApplyModifiedPropertiesWithoutUndo();

            Rigidbody body = root.AddComponent<Rigidbody>();
            body.isKinematic = false;
            body.useGravity = false;

            EnemyCombatFeedback feedback = root.AddComponent<EnemyCombatFeedback>();
            SerializedObject soF = new SerializedObject(feedback);
            soF.FindProperty("damageable").objectReferenceValue = damageable;
            soF.FindProperty("knockbackRigidbody").objectReferenceValue = body;
            soF.FindProperty("knockbackImpulseForce").floatValue = 10f;
            soF.FindProperty("hitStunSeconds").floatValue = 0f;
            soF.ApplyModifiedPropertiesWithoutUndo();

            damageable.ResetToFullHealth();

            body.velocity = new Vector3(3f, 4f, 1f);

            bool applied = damageable.TryApplyDamage(1f, new Vector3(-10f, 0f, 0f));
            Assert.IsTrue(applied);

            MethodInfo lateUpdate = typeof(EnemyCombatFeedback).GetMethod(
                "LateUpdate",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(lateUpdate);
            lateUpdate.Invoke(feedback, null);

            Assert.That(body.velocity.x, Is.EqualTo(10f).Within(0.001f));
            Assert.That(body.velocity.y, Is.EqualTo(4f).Within(0.001f));
            Assert.That(body.velocity.z, Is.EqualTo(0f).Within(0.001f));

            UnityEngine.Object.DestroyImmediate(maxHp);
            UnityEngine.Object.DestroyImmediate(root);
        }
    }
}
