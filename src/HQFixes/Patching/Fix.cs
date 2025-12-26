using System;
using System.Collections.Generic;
using System.Reflection;

namespace HQFixes;

public class Fix
{
	public Type type;
	public string func;
	public bool enabled;

	public MethodInfo? specificPrefix = null;
	public MethodInfo? specificPostfix = null;

	public Fix(Type patchType, string funcName, bool config)
	{
		type = patchType;
		func = funcName;
		enabled = config;
	}

	public Fix(Type patchType, string funcName, bool config, FixFolder parent)
	{
		type = patchType;
		func = funcName;
		enabled = config;
		parent.fixes ??= new List<Fix>();
		parent.fixes.Add(this);
	}

	public Fix(Type patchType, string funcName, bool config, MethodInfo? pre, MethodInfo? post)
	{
		type = patchType;
		func = funcName;
		enabled = config;
		specificPrefix = pre;
		specificPostfix = post;
	}

	public Fix(Type patchType, string funcName, bool config, FixFolder parent, MethodInfo? pre, MethodInfo? post)
	{
		type = patchType;
		func = funcName;
		enabled = config;
		specificPrefix = pre;
		specificPostfix = post;
		parent.fixes ??= new List<Fix>();
		parent.fixes.Add(this);
	}
}


