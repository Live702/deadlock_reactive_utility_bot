
void FUN_1806ee210(longlong param_1,int param_2,char param_3)

{
  int iVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  ulonglong uVar4;
  char cVar5;
  longlong *plVar6;
  undefined8 uVar7;
  undefined4 extraout_var;
  undefined *puVar8;
  undefined8 *puVar9;
  longlong lVar10;
  undefined *puVar11;
  undefined8 uStackX_8;
  undefined4 auStackX_10 [2];
  
  plVar2 = *(longlong **)(param_1 + 0x38);
  lVar10 = (longlong)param_2;
  if (*(int *)(param_1 + 0x48) == 0) {
    uStackX_8 = **(undefined8 **)(param_1 + 0x60);
    (**(code **)(*plVar2 + 0xc40))(plVar2,&uStackX_8);
  }
  *(undefined4 *)(lVar10 * 0x38 + 0x183c32870) = 0;
  uVar7 = rdtsc();
  *(undefined8 *)(lVar10 * 0x38 + 0x183c32868) = uVar7;
  puVar3 = *(undefined8 **)(param_1 + 0x60);
  iVar1 = *(int *)(param_1 + 0x48);
  if ((((puVar3 == (undefined8 *)0x0) || (iVar1 < 0)) || (*(int *)(puVar3 + 2) <= iVar1)) ||
     (puVar9 = (undefined8 *)((longlong)iVar1 * 0x30 + puVar3[1]), puVar9 == (undefined8 *)0x0)) {
    puVar8 = &UNK_1829c0fa6;
    if (*(undefined **)(plVar2[2] + 0x20) != (undefined *)0x0) {
      puVar8 = *(undefined **)(plVar2[2] + 0x20);
    }
    if (puVar3 == (undefined8 *)0x0) {
      puVar11 = &UNK_182b04b34;
    }
    else {
      puVar11 = &UNK_1829c0fa6;
      if ((undefined *)*puVar3 != (undefined *)0x0) {
        puVar11 = (undefined *)*puVar3;
      }
    }
    Msg(&UNK_182b20470,puVar11,puVar8);
  }
  else {
    if (param_3 == '\0') {
      puVar8 = &UNK_182b204b8;
    }
    else {
      puVar8 = &UNK_1829c0fa6;
      if ((undefined *)*puVar9 != (undefined *)0x0) {
        puVar8 = (undefined *)*puVar9;
      }
    }
    *(undefined **)(lVar10 * 0x38 + 0x183c32850) = puVar8;
    cVar5 = func_0x000180e1fe20(plVar2,0x100000000);
    if (cVar5 != '\0') {
      FUN_180622270(plVar2,1,&UNK_182b204c0,puVar8);
    }
    *(undefined4 *)(param_1 + 0x4c) = 1;
    *(undefined2 *)(param_1 + 0x58) = 0;
    FUN_180a0e320(auStackX_10,
                  *(undefined4 *)(*(longlong *)(*(longlong *)(param_1 + 0x38) + 0x10) + 0x38));
    *(undefined4 *)(param_1 + 0x54) = auStackX_10[0];
    plVar6 = (longlong *)FUN_181ba8330(plVar2);
    cVar5 = (**(code **)(*plVar6 + 0xd0))(plVar6);
    if (cVar5 == '\x02') {
      uVar7 = func_0x000181ba7b10(plVar2);
      puVar8 = &UNK_1829c0fa6;
      if ((undefined *)*puVar9 != (undefined *)0x0) {
        puVar8 = (undefined *)*puVar9;
      }
      uStackX_8 = _MakeGlobalSymbol(puVar8);
      func_0x000180612760(uVar7,&uStackX_8);
    }
    FUN_18060a330(plVar2,puVar9,0);
    uVar4 = rdtsc();
    *(ulonglong *)(lVar10 * 0x38 + 0x183c32868) =
         (CONCAT44(extraout_var,(int)uVar4) | uVar4 & 0xffffffff00000000) -
         *(longlong *)(lVar10 * 0x38 + 0x183c32868);
  }
  return;
}

