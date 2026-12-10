
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_180844540(longlong param_1)

{
  char cVar1;
  longlong lVar2;
  undefined8 uVar3;
  float *pfVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  float fVar7;
  float extraout_XMM0_Da;
  float fStackX_10;
  float fStackX_14;
  ulonglong auStackX_18 [2];
  undefined8 uStack_28;
  undefined4 uStack_20;
  
  lVar2 = func_0x0001805efdd0();
  if (lVar2 != 0) {
    FUN_180a0e320(&fStackX_10,*(undefined4 *)(*(longlong *)(param_1 + 0x10) + 0x38));
    fVar7 = (float)func_0x000180252070(&fStackX_10,param_1 + 0x1880);
    if (fVar7 < *(float *)(*(longlong *)(param_1 + 800) + 0xcb4)) {
      return 1;
    }
    lVar2 = *(longlong *)(param_1 + 0x1868) + 0x10e0;
    if (lVar2 != 0) {
      cVar1 = func_0x0001805576e0(lVar2);
      if (cVar1 != '\0') {
        return 1;
      }
      lVar2 = func_0x000180545bf0(lVar2);
      if (lVar2 != 0) {
        return 1;
      }
    }
    uVar3 = func_0x0001805efdd0(param_1);
    pfVar4 = (float *)FUN_180e1cb90(uVar3);
    puVar5 = (undefined8 *)FUN_180e1cb90(param_1);
    uStack_28 = *puVar5;
    uStack_20 = *(undefined4 *)(puVar5 + 1);
    fStackX_10 = *pfVar4 - (float)uStack_28;
    fStackX_14 = pfVar4[1] - (float)((ulonglong)uStack_28 >> 0x20);
    fVar7 = *(float *)(*(longlong *)(param_1 + 800) + 0xc6c);
    func_0x0001802975f0(&fStackX_10);
    if (extraout_XMM0_Da <= fVar7 * fVar7) {
      uVar3 = func_0x0001805efdd0(param_1);
      uVar6 = (**(code **)(**(longlong **)(param_1 + 0x1868) + 0x5c8))
                        (*(longlong **)(param_1 + 0x1868),&uStack_28);
      cVar1 = FUN_180c39e20(uVar6,uVar3,1);
      if (((cVar1 != '\0') &&
          (func_0x0001806ece40(param_1 + 0xe08,auStackX_18,0), auStackX_18[0] != _DAT_183c62920)) &&
         (auStackX_18[0] != _DAT_183c62928)) {
        return 1;
      }
    }
  }
  return 0;
}

