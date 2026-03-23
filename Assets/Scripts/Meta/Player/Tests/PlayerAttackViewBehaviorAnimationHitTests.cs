using System.Reflection;
using Madbox.App.Animation;
using Madbox.Entities;
using Madbox.Players;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Madbox.Players.Tests
{
    public sealed class PlayerAttackViewBehaviorAnimationHitTests
    {
       
        private static void AssignPlayerAttackBehaviorFields(
            PlayerAttackViewBehavior behavior,
            AnimationEventRouter router,
            AnimationEventDefinition hitEvent,
            EntityAttribute attackDamageAttribute)
        {
            SerializedObject behaviorSo = new SerializedObject(behavior);
            behaviorSo.FindProperty("animationEventRouter").objectReferenceValue = router;
            behaviorSo.FindProperty("attackHitEvent").objectReferenceValue = hitEvent;
            behaviorSo.FindProperty("attackDamageAttribute").objectReferenceValue = attackDamageAttribute;
            behaviorSo.FindProperty("attackDamageWhenAttributeMissing").floatValue = 1f;
            behaviorSo.FindProperty("attackRangeAttribute").objectReferenceValue = null;
            behaviorSo.FindProperty("isAliveAttribute").objectReferenceValue = null;
            behaviorSo.FindProperty("rayOriginHeight").floatValue = 0.5f;
            behaviorSo.FindProperty("enemyLayers").intValue = ~0;
            behaviorSo.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ConfigureDamageable(Damageable damageable, Entity entity, EntityAttribute maxHpAttribute)
        {
            SerializedObject so = new SerializedObject(damageable);
            so.FindProperty("entity").objectReferenceValue = entity;
            so.FindProperty("maxHpAttribute").objectReferenceValue = maxHpAttribute;
            so.FindProperty("resetHealthInAwake").boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetEntityAttributeBase(Entity entity, EntityAttribute attribute, float baseValue)
        {
            SerializedObject so = new SerializedObject(entity);
            SerializedProperty list = so.FindProperty("attributeEntries");
            list.arraySize = 1;
            SerializedProperty entry = list.GetArrayElementAtIndex(0);
            entry.FindPropertyRelative("attribute").objectReferenceValue = attribute;
            entry.FindPropertyRelative("baseValue").floatValue = baseValue;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"Field '{fieldName}' not found on {target.GetType().Name}.");
            field.SetValue(target, value);
        }
    }
}
