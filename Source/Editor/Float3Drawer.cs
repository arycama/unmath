using UnityEngine;
using UnityEditor;
using Unmath;

[CustomPropertyDrawer(typeof(Float3))]
public class Float3DrawerDrawer : PropertyDrawer
{
	public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
	{
		_ = EditorGUI.BeginProperty(position, label, property);
		var x = property.FindPropertyRelative("x");
		var y = property.FindPropertyRelative("y");
		var z = property.FindPropertyRelative("z");
		var v = EditorGUI.Vector3Field(position, label, new(x.floatValue, y.floatValue, z.floatValue));
		x.floatValue = v.x;
		y.floatValue = v.y;
		z.floatValue = v.z;
		EditorGUI.EndProperty();
	}
}