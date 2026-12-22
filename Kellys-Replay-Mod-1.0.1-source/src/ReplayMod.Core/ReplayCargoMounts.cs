using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using ReplayMod.Events.ConcreteEvents;

namespace ReplayMod.Core;

// Bind through native part IDs and part-local slots, not world hierarchy paths:
// complex aircraft physics can reparent whole parts during live recording.
internal sealed class ReplayCargoMounts
{
    private readonly (string key,Component mount)[] entries;
    internal int Count=>entries.Length;
    internal bool IsValid=>entries.All(entry=>entry.mount!=null);
    internal ReplayCargoMounts(Aircraft aircraft)
    {
        var result=new List<(string,Component)>();
        if(aircraft?.partLookup!=null)foreach(var part in aircraft.partLookup.Where(p=>p!=null&&p.id.IsValid).OrderBy(p=>p.id.Index))
        {
            var mounts=part.GetComponentsInChildren<Component>(true)
                .Where(component=>component!=null&&IsSupportedCargoComponent(component))
                .Where(component=>IsCargoForAircraft(component,aircraft,part))
                .OrderBy(component=>component.transform.GetSiblingIndex())
                .ToArray();
            for(int i=0;i<mounts.Length;i++)result.Add((part.id.Index+":"+i+":"+GetCargoKey(mounts[i]),mounts[i]));
        }
        entries=result.ToArray();
    }
    private static bool IsSupportedCargoComponent(Component component)
    {
        var name=component.GetType().Name;
        return name=="MountedCargo"||name=="UnitCargo"||name=="CarriedUnit";
    }
    private static bool IsCargoForAircraft(Component component,Aircraft aircraft,UnitPart part)
    {
        var type=component.GetType();
        if(type.Name!="MountedCargo")return component.transform!=null;
        var attached=GetValue(type,component,"attachedUnit");
        var hardpoint=GetValue(type,component,"hardpoint");
        if(attached!=null&&!ReferenceEquals(attached,aircraft))return false;
        if(hardpoint!=null)
        {
            var hardpointPart=hardpoint.GetType().GetField("part",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)?.GetValue(hardpoint);
            if(hardpointPart!=null&&!ReferenceEquals(hardpointPart,part))return false;
        }
        return true;
    }
    private static string GetCargoKey(Component component)
    {
        var cargo=GetValue(component.GetType(),component,"cargo");
        if(cargo!=null)
        {
            var jsonKey=cargo.GetType().GetField("jsonKey",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)?.GetValue(cargo) as string;
            if(!string.IsNullOrEmpty(jsonKey))return jsonKey;
        }
        var shown=GetValue(component.GetType(),component,"shownDefinition");
        if(shown!=null)
        {
            var jsonKey=shown.GetType().GetField("jsonKey",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)?.GetValue(shown) as string;
            if(!string.IsNullOrEmpty(jsonKey))return jsonKey;
        }
        return component.GetType().Name;
    }
    private static object GetValue(Type type,object instance,string name)
    {
        var field=type.GetField(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
        if(field!=null)return field.GetValue(instance);
        var property=type.GetProperty(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
        return property?.GetValue(instance,null);
    }
    private static bool TrySetValue(Type type,object instance,string name,object value)
    {
        var field=type.GetField(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
        if(field!=null)
        {
            try{field.SetValue(instance,value);return true;}catch{return false;}
        }
        var property=type.GetProperty(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
        if(property!=null&&property.CanWrite)
        {
            try{property.SetValue(instance,value,null);return true;}catch{return false;}
        }
        return false;
    }
    private static int GetAmmo(Component component)
    {
        foreach(var name in new[]{"ammo","GetAmmoLoaded","GetAmmoTotal"})
        {
            var method=component.GetType().GetMethod(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic, null, Type.EmptyTypes, null);
            if(method!=null)
            {
                try
                {
                    var result=method.Invoke(component,null);
                    if(result is int methodInt)return methodInt;if(result is float methodFloat)return (int)Math.Round(methodFloat);
                }
                catch{}
            }
            var value=GetValue(component.GetType(),component,name);
            if(value is int fieldInt)return fieldInt;if(value is float fieldFloat)return (int)Math.Round(fieldFloat);
        }
        return 0;
    }
    private static bool GetFired(Component component)
    {
        var value=GetValue(component.GetType(),component,"fired");
        return value is bool fired&&fired;
    }
    private static void SetCargoState(Component mount,bool fired,int ammo)
    {
        TrySetValue(mount.GetType(),mount,"fired",fired);
        TrySetValue(mount.GetType(),mount,"ammo",ammo);
    }
    internal CargoMountPose[] Capture()
    {
        var result=new CargoMountPose[entries.Length];
        for(int i=0;i<entries.Length;i++)
        {
            var (key,mount)=entries[i];
            if(mount==null)throw new InvalidOperationException("Cargo mount was destroyed during capture");
            result[i]=new CargoMountPose{key=key,active=mount.gameObject.activeSelf,fired=GetFired(mount),ammo=GetAmmo(mount),
                position=mount.transform.localPosition,rotation=mount.transform.localRotation};
        }
        return result;
    }
    internal bool Apply(CargoMountPose[] snapshot)
    {
        if(snapshot==null||snapshot.Length!=entries.Length)return false;
        for(int i=0;i<entries.Length;i++)if(entries[i].mount==null||!string.Equals(entries[i].key,snapshot[i].key,StringComparison.Ordinal))return false;
        for(int i=0;i<entries.Length;i++)
        {
            var mount=entries[i].mount;var pose=snapshot[i];
            SetCargoState(mount,pose.fired,pose.ammo);
            mount.transform.localPosition=pose.position;mount.transform.localRotation=pose.rotation;
            if(mount.gameObject.activeSelf!=pose.active)mount.gameObject.SetActive(pose.active);
        }
        return true;
    }
}
