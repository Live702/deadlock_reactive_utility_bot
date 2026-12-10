
bool FUN_180d49fa0(longlong *param_1)

{
  code *pcVar1;
  char cVar2;
  longlong lVar3;
  undefined8 uVar4;
  char *pcVar5;
  undefined1 auStackX_10 [8];
  undefined1 auStackX_18 [16];
  
  lVar3 = func_0x0001805efdd0();
  if (lVar3 != 0) {
    pcVar1 = *(code **)(*param_1 + 0xda8);
    uVar4 = func_0x0001805efdd0(param_1);
    cVar2 = (*pcVar1)(param_1,uVar4);
    if (cVar2 == '\0') {
      return true;
    }
  }
  cVar2 = (**(code **)(*(longlong *)param_1[0x1a8] + 0xe8))();
  if (cVar2 == '\0') {
    FUN_180a0e320(auStackX_18,*(undefined4 *)(param_1[2] + 0x38));
    pcVar5 = (char *)func_0x0001802539c0((longlong)param_1 + 0x1564,auStackX_10,auStackX_18);
    return *pcVar5 == -1;
  }
  return true;
}

