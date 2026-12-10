
void FUN_180d42b40(longlong *param_1)

{
  code *pcVar1;
  char cVar2;
  uint uVar3;
  code *pcVar4;
  longlong *plVar5;
  undefined4 auStackX_8 [2];
  undefined *puStack_58;
  longlong lStack_50;
  undefined8 uStack_48;
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined *puStack_28;
  
  lStack_50 = 0x1e;
  puStack_58 = &UNK_182c241f0;
  uStack_48 = &UNK_182c241d8;
  puStack_28 = &UNK_182c241d8;
  uStack_38 = 0x82c241f0;
  uStack_34 = 1;
  uStack_30 = 0x1e;
  uStack_2c = 0;
  pcVar4 = (code *)_EnterScopeInternalBudgetFlags___VProfScopeHelper__0A__0A___SAP6AXXZPEBDAEAUVProfBudgetGroupCallSite__AEBVCUtlSourceLocation___Z
                             (&UNK_182c24248,0x183736c70,&uStack_38);
  cVar2 = (**(code **)(*param_1 + 0xc0))(param_1);
  if (cVar2 == '\0') {
    FUN_180d3d0b0(param_1);
    plVar5 = (longlong *)func_0x0001806ed8c0(param_1);
    pcVar1 = *(code **)(*plVar5 + 0xd20);
    FUN_180a0e320(auStackX_8,*(undefined4 *)(*(longlong *)(param_1[7] + 0x10) + 0x38));
    (*pcVar1)(plVar5,auStackX_8[0],1);
    plVar5 = (longlong *)FUN_180e1cb90(param_1[7]);
    param_1[0x25] = *plVar5;
    *(int *)(param_1 + 0x26) = (int)plVar5[1];
    lStack_50 = 0;
    uStack_48 = (undefined *)0x0;
    puStack_58 = (undefined *)((ulonglong)puStack_58 & 0xffffffff00000000);
    FUN_180d34770(0x183736ea0,param_1 + 0x24,&puStack_58);
    plVar5 = (longlong *)func_0x0001806ed8c0(param_1);
    if ((plVar5 == (longlong *)0x0) || (1 < (byte)(*(char *)((longlong)plVar5 + 0x2f1) - 1U))) {
      plVar5 = (longlong *)0x0;
    }
    (**(code **)(*plVar5 + 0xfd8))(plVar5,&puStack_58);
    puStack_58 = (undefined *)((ulonglong)puStack_58 & 0xffffffff00000000);
    if (((ulonglong)uStack_48 & 0xc000000000000000) == 0) {
      uVar3 = uStack_48._4_4_;
      if (lStack_50 != 0) {
        (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))();
        lStack_50 = 0;
        uVar3 = uStack_48._4_4_;
      }
      uStack_48 = (undefined *)((ulonglong)uStack_48 & 0xffffffff00000000);
      if (((uVar3 & 0xc0000000) == 0) && (lStack_50 != 0)) {
        (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))();
      }
    }
  }
  (*pcVar4)();
  return;
}

