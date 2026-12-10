
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f2cd0(longlong *param_1,undefined8 *param_2,undefined8 param_3,undefined8 *param_4)

{
  uint uVar1;
  char cVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined8 uStackX_8;
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined *puStack_28;
  
  if ((int)param_1[0x188] != 3) goto LAB_1805f2de9;
  if (param_1[0x1a8] != 0) {
    uVar1 = *(uint *)(param_1[0x1a8] + 0x48);
    if ((uVar1 == 0xffffffff) || (_DAT_1839cbf50 == 0)) {
LAB_1805f2d62:
      lVar6 = 0;
    }
    else {
      if ((uVar1 == 0xfffffffe) ||
         ((lVar6 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar1 & 0x7fff) >> 9) * 8),
          lVar6 == 0 ||
          (plVar3 = (longlong *)((ulonglong)(uVar1 & 0x1ff) * 0x70 + lVar6),
          plVar3 == (longlong *)0x0)))) {
        plVar3 = (longlong *)0x0;
      }
      else if (*(uint *)(plVar3 + 2) != uVar1) {
        plVar3 = (longlong *)0x0;
      }
      if (plVar3 == (longlong *)0x0) goto LAB_1805f2d62;
      lVar6 = *plVar3;
    }
    if (lVar6 != 0) goto LAB_1805f2de9;
  }
  _DevMsg__YAXPEBDZZ(&UNK_182b05b28);
  *(undefined4 *)((longlong)param_1 + 0xc44) = 2;
  if ((int)param_1[0x188] != 2) {
    if ((int)param_1[0x188] == 7) {
      puStack_28 = &UNK_182b04490;
      uStack_38 = 0x82b042d0;
      uStack_34 = 1;
      uStack_30 = 0xb23;
      uStack_2c = 0;
      FUN_180613010(param_1,2,&uStack_38);
    }
    else {
      FUN_1805f7090(param_1,2);
    }
  }
LAB_1805f2de9:
  cVar2 = (**(code **)(*param_1 + 0xca0))(param_1);
  if (cVar2 == '\0') {
    puVar4 = (undefined8 *)(**(code **)(*param_1 + 0xc48))(param_1,&uStackX_8);
  }
  else {
    puVar4 = (undefined8 *)(**(code **)(*param_1 + 0xca8))();
  }
  uStackX_8 = *puVar4;
  *param_4 = uStackX_8;
  uVar5 = FUN_1806edc90(param_1,&uStackX_8,param_3);
  *param_2 = uVar5;
  return;
}

