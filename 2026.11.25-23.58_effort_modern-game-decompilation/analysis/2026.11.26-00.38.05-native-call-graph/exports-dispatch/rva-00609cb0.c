
void FUN_180609cb0(longlong *param_1,undefined8 param_2)

{
  longlong lVar1;
  ushort *puVar2;
  undefined1 auStackX_8 [8];
  
  *(undefined1 *)((longlong)param_1 + 0xd34) = 1;
  lVar1 = FUN_1805e3060();
  puVar2 = (ushort *)(**(code **)(*param_1 + 0xd58))(param_1,auStackX_8);
  FUN_1805da5c0(param_1 + 0x19d,
                *(longlong *)(*(longlong *)(lVar1 + 8) + (ulonglong)*puVar2 * 8) + 0xa4,
                param_1 + 0x19d);
  lVar1 = FUN_1805e3060();
  puVar2 = (ushort *)(**(code **)(*param_1 + 0xd58))(param_1,auStackX_8);
  FUN_1805da5c0((longlong)param_1 + 0xd0c,
                *(longlong *)(*(longlong *)(lVar1 + 8) + (ulonglong)*puVar2 * 8) + 0xa4,
                (longlong)param_1 + 0xd0c);
  (**(code **)(*param_1 + 0xc08))(param_1,param_2);
  *(undefined1 *)((longlong)param_1 + 0xd34) = 0;
  return;
}

