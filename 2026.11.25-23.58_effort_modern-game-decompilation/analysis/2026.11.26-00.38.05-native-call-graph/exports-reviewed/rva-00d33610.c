
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180d33610(longlong *param_1)

{
  char cVar1;
  code *pcVar2;
  longlong lVar3;
  longlong *plVar4;
  undefined4 uVar5;
  undefined4 uStack_70;
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  undefined *puStack_48;
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined *puStack_28;
  
  uStack_58 = 0x82c24c40;
  uStack_54 = 1;
  uStack_50 = 0x708;
  uStack_4c = 0;
  puStack_48 = &UNK_182b54190;
  pcVar2 = (code *)_EnterScopeInternalBudgetFlags___VProfScopeHelper__0A__0A___SAP6AXXZPEBDAEAUVProfBudgetGroupCallSite__AEBVCUtlSourceLocation___Z
                             (&UNK_182c24eb8,0x183736dd8,&uStack_58);
  cVar1 = func_0x000180e202f0(param_1,0x14);
  if (cVar1 == '\0') {
    cVar1 = func_0x000180e202f0(param_1,0x1f);
    if (cVar1 == '\0') {
      cVar1 = func_0x000180e202f0(param_1,0x51);
      if (cVar1 == '\0') {
        cVar1 = func_0x000180e202f0(param_1,0x15e);
        if (cVar1 == '\0') goto LAB_180d336fd;
      }
    }
  }
  uStack_38 = 0x82c24c40;
  uStack_34 = 1;
  uStack_30 = 0x70c;
  uStack_2c = 0;
  puStack_28 = &UNK_182b54190;
  (**(code **)(*param_1 + 0xd50))(param_1,_DAT_183736c34,&uStack_38);
LAB_180d336fd:
  cVar1 = func_0x000180e202f0(param_1,0xd);
  if (cVar1 != '\0') {
    uStack_38 = 0x82c24c40;
    uStack_34 = 1;
    uStack_30 = 0x711;
    uStack_2c = 0;
    puStack_28 = &UNK_182b54190;
    (**(code **)(*param_1 + 0xd50))(param_1,_DAT_183736c40,&uStack_38);
  }
  lVar3 = FUN_180543870(param_1 + 0x229);
  if (lVar3 != 0) {
    uStack_38 = 0x82c24c40;
    uStack_34 = 1;
    uStack_30 = 0x716;
    uStack_2c = 0;
    puStack_28 = &UNK_182b54190;
    (**(code **)(*param_1 + 0xd50))(param_1,_DAT_183736c44,&uStack_38);
  }
  cVar1 = func_0x000180e202f0(param_1,0xe);
  if (cVar1 != '\0') {
    uStack_38 = 0x82c24c40;
    uStack_34 = 1;
    uStack_30 = 0x71b;
    uStack_2c = 0;
    puStack_28 = &UNK_182b54190;
    (**(code **)(*param_1 + 0xd50))(param_1,_DAT_183736c4c,&uStack_38);
  }
  cVar1 = func_0x000180e202f0(param_1,100);
  if (cVar1 != '\0') {
    uStack_38 = 0x82c24c40;
    uStack_34 = 1;
    uStack_30 = 0x720;
    uStack_2c = 0;
    puStack_28 = &UNK_182b54190;
    (**(code **)(*param_1 + 0xd50))(param_1,_DAT_183736c38,&uStack_38);
  }
  cVar1 = func_0x000180e202f0(param_1,0x65);
  if (cVar1 != '\0') {
    uStack_38 = 0x82c24c40;
    uStack_34 = 1;
    uStack_30 = 0x725;
    uStack_2c = 0;
    puStack_28 = &UNK_182b54190;
    (**(code **)(*param_1 + 0xd50))(param_1,_DAT_183736c3c,&uStack_38);
  }
  plVar4 = (longlong *)func_0x0001805efdd0(param_1);
  if (plVar4 == (longlong *)0x0) {
    uStack_70 = 0x737;
    uVar5 = _DAT_183736c54;
  }
  else {
    cVar1 = (**(code **)(*plVar4 + 0x530))(plVar4);
    if (cVar1 == '\0') {
      uStack_38 = 0x82c24c40;
      uStack_34 = 1;
      uStack_30 = 0x731;
      uStack_2c = 0;
      puStack_28 = &UNK_182b54190;
      (**(code **)(*param_1 + 0xd50))(param_1,_DAT_183736c54,&uStack_38);
      uStack_70 = 0x732;
      uVar5 = _DAT_183bcac90;
    }
    else {
      cVar1 = (**(code **)(*(longlong *)param_1[0x18a] + 0xe0))((longlong *)param_1[0x18a],plVar4);
      if (cVar1 == '\0') {
        func_0x0001805e23c0(param_1,_DAT_183bcac6c);
      }
      else {
        puStack_28 = &UNK_182c24ee0;
        uStack_38 = 0x82c24c40;
        uStack_34 = 1;
        uStack_30 = 0x741;
        uStack_2c = 0;
        (**(code **)(*param_1 + 0xd50))(param_1,_DAT_183bcac6c,&uStack_38);
      }
      cVar1 = (**(code **)(*param_1 + 0xfe8))(param_1);
      if (cVar1 != '\0') {
        cVar1 = (**(code **)(*param_1 + 0xda8))(param_1,plVar4);
        if (cVar1 != '\0') {
          (**(code **)(*param_1 + 0x10e0))(param_1,plVar4);
        }
      }
      uStack_70 = 0x72d;
      uVar5 = _DAT_183736c50;
    }
  }
  uStack_38 = 0x82c24c40;
  uStack_34 = 1;
  uStack_30 = uStack_70;
  uStack_2c = 0;
  puStack_28 = &UNK_182b54190;
  (**(code **)(*param_1 + 0xd50))(param_1,uVar5,&uStack_38);
  (*pcVar2)();
  return;
}

