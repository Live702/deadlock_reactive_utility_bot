
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805c43a0(longlong *param_1,longlong param_2,short param_3)

{
  char cVar1;
  int iVar2;
  longlong *plVar3;
  float fVar4;
  undefined8 uStackX_8;
  undefined4 auStackX_18 [2];
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined *puStack_28;
  
  if (param_3 != 0) {
    if (param_3 != 1) {
      return;
    }
    if (*(float *)(param_2 + 8) != 0.0) {
      uStackX_8 = 0;
      iVar2 = FUN_1805f2a10(param_1,&uStackX_8);
      if (iVar2 == 0) {
        FUN_180a0e320(auStackX_18,*(undefined4 *)(param_1[2] + 0x38));
        *(undefined4 *)((longlong)param_1 + 0xe5c) = auStackX_18[0];
      }
      else {
        auStackX_18[0] = *(undefined4 *)((longlong)param_1 + 0xe5c);
        FUN_180a0e320(&uStackX_8,*(undefined4 *)(param_1[2] + 0x38));
        fVar4 = (float)func_0x000180252070(&uStackX_8,auStackX_18);
        if (*(float *)(param_2 + 8) <= fVar4 && fVar4 != *(float *)(param_2 + 8)) {
          func_0x0001806eceb0(param_1 + 0x1c1,&uStackX_8);
          cVar1 = FUN_1805f4480(param_1,_DAT_183bcac94);
          if (cVar1 == '\0') {
            *(undefined4 *)((longlong)param_1 + 0xe54) = 3;
            param_1[0x1d4] = (longlong)&UNK_182b05a40;
            param_1[0x1d5] = 0x428;
            param_1[0x1d6] = (longlong)&UNK_182b05e08;
          }
          plVar3 = (longlong *)(param_1[0x1da] + 0x48);
          if (param_1[0x1da] == 0) {
            plVar3 = (longlong *)0x0;
          }
          uStack_38 = 0x82b05a40;
          uStack_34 = 1;
          uStack_30 = 0x42b;
          uStack_2c = 0;
          puStack_28 = &UNK_182b05e08;
          (**(code **)(*plVar3 + 0x68))(0x82b05a40,2,0,&uStack_38);
          return;
        }
      }
    }
  }
  uStackX_8 = 0;
  (**(code **)(*param_1 + 0xe90))(param_1,&uStackX_8);
  return;
}

