using UnityEngine;
using UnityEditor;
using Unmath;

[CustomPropertyDrawer(typeof(Float2))]
public class Float2Drawer : PropertyDrawer
{
	public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
	{
		_ = EditorGUI.BeginProperty(position, label, property);
		var x = property.FindPropertyRelative("x");
		var y = property.FindPropertyRelative("y");
		var v = EditorGUI.Vector2Field(position, label, new(x.floatValue, y.floatValue));
		x.floatValue = v.x;
		y.floatValue = v.y;
		EditorGUI.EndProperty();
	}
}