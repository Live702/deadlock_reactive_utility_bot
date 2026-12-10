
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_180d2b430(longlong *param_1)

{
  code *pcVar1;
  longlong lVar2;
  int iVar3;
  undefined4 *puVar4;
  code *pcVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  undefined1 *puVar8;
  undefined1 auStackX_8 [8];
  undefined1 auStackX_10 [8];
  undefined8 uStack_90;
  undefined1 auStack_88 [32];
  int aiStack_68 [2];
  ulonglong uStack_60;
  int iStack_58;
  uint uStack_54;
  undefined *puStack_50;
  undefined8 uStack_48;
  undefined *puStack_40;
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined *puStack_28;
  
  uStack_90 = 0x180d2b45f;
  FUN_180a0e320(auStackX_8,*(undefined4 *)(param_1[2] + 0x38));
  uStack_90 = 0x180d2b474;
  puVar4 = (undefined4 *)func_0x000180252080(auStackX_10,auStackX_8,_DAT_1829d731c);
  *(undefined4 *)((longlong)param_1 + 0x1564) = *puVar4;
  uStack_90 = 0x180d2b490;
  iVar3 = (**(code **)(*(longlong *)param_1[0x1a8] + 0xd8))();
  if (iVar3 < 1) {
    uVar6 = 0;
  }
  else {
    uStack_48 = 0xa8c;
    puStack_50 = &UNK_182c24c40;
    puStack_40 = &UNK_182c24f68;
    puStack_28 = &UNK_182c24f68;
    uStack_38 = 0x82c24c40;
    uStack_34 = 1;
    uStack_30 = 0xa8c;
    uStack_2c = 0;
    uStack_90 = 0x180d2b4e9;
    pcVar5 = (code *)_EnterScopeInternalBudgetFlags___VProfScopeHelper__0A__0A___SAP6AXXZPEBDAEAUVProfBudgetGroupCallSite__AEBVCUtlSourceLocation___Z
                               (&UNK_182c24f78,0x183736de8,&uStack_38);
    uVar7 = (longlong)iVar3 * 0x10 + 0x1f;
    if (uVar7 <= (longlong)iVar3 * 0x10 + 0x10U) {
      uVar7 = 0xffffffffffffff0;
    }
    uVar7 = uVar7 & 0xfffffffffffffff0;
    uStack_90 = 0x180d2b51a;
    FUN_1828cd6e0();
    lVar2 = -uVar7;
    uStack_54 = 0x40000000;
    aiStack_68[0] = 0;
    uStack_60 = (longlong)&iStack_58 + lVar2 & 0xfffffffffffffff0;
    iStack_58 = iVar3;
    *(undefined8 *)(auStackX_10 + lVar2 + -0xa0) = 0x180d2b548;
    FUN_180d35440(param_1,aiStack_68);
    puVar8 = auStack_88 + lVar2;
    if (aiStack_68[0] == 0) {
      uVar6 = 0;
    }
    else {
      pcVar1 = *(code **)(*param_1 + 0x1060);
      *(undefined8 *)(auStackX_10 + lVar2 + -0xa0) = 0x180d2b55e;
      uVar6 = (*pcVar1)(param_1,aiStack_68);
      puVar8 = auStack_88 + lVar2;
    }
    aiStack_68[0] = 0;
    if ((uStack_54 & 0xc0000000) == 0) {
      if (uStack_60 != 0) {
        pcVar1 = *(code **)(**(longlong **)g_pMemAlloc_exref + 0x18);
        *(undefined8 *)(puVar8 + -8) = 0x180d2b58d;
        (*pcVar1)();
        uStack_60 = 0;
      }
      iStack_58 = 0;
      if ((uStack_54 & 0xc0000000) == 0) {
        if (uStack_60 != 0) {
          pcVar1 = *(code **)(**(longlong **)g_pMemAlloc_exref + 0x18);
          *(undefined8 *)(puVar8 + -8) = 0x180d2b5b7;
          (*pcVar1)();
          uStack_60 = 0;
        }
        iStack_58 = 0;
      }
    }
    *(undefined8 *)(puVar8 + -8) = 0x180d2b5c1;
    (*pcVar5)();
  }
  return uVar6;
}

