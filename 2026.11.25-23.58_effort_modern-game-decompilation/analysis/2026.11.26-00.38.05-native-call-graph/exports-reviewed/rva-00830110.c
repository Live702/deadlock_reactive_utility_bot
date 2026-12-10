
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong FUN_180830110(longlong *param_1)

{
  code *pcVar1;
  int iVar2;
  char *pcVar3;
  ulonglong uVar4;
  undefined8 uVar5;
  longlong *plVar6;
  longlong *plVar7;
  undefined8 uVar8;
  longlong lVar9;
  undefined4 *puVar10;
  float fVar11;
  float fVar12;
  float extraout_XMM0_Da;
  float extraout_XMM0_Da_00;
  undefined4 uVar13;
  int aiStackX_8 [2];
  undefined1 auStackX_10 [8];
  undefined1 auStack_48 [48];
  
  FUN_180a0e320(auStackX_10,*(undefined4 *)(param_1[2] + 0x38));
  pcVar3 = (char *)func_0x0001802539c0((longlong)param_1 + 0x1894,aiStackX_8,auStackX_10);
  if ('\0' < *pcVar3) {
    param_1[0x2e6] = param_1[0x2e6] | 0x100000000;
    return 0x100000001;
  }
  uVar4 = _DAT_183c62870;
  if (*(char *)(_DAT_183c62870 + 0x58) == '\0') {
    FUN_1824dc580(param_1,aiStackX_8);
    aiStackX_8[0] = *(int *)(_DAT_183823e00 + 0x44) + aiStackX_8[0];
    uVar4 = (longlong)aiStackX_8[0] / (longlong)*(int *)(_DAT_183c62820 + 0x58) & 0xffffffff;
    if (((aiStackX_8[0] % *(int *)(_DAT_183c62820 + 0x58) == 0) &&
        (uVar4 = FUN_1807de770(param_1[0x30e]), (char)uVar4 == '\0')) &&
       (uVar4 = FUN_18081a6d0(param_1), (char)uVar4 == '\0')) {
      uVar5 = func_0x0001805efdd0(param_1);
      uVar4 = FUN_180c4aca0(uVar5);
      if ((char)uVar4 == '\0') {
        plVar6 = (longlong *)FUN_180c49100(param_1[0x30d]);
        uVar4 = 0;
        if (plVar6 != (longlong *)0x0) {
          lVar9 = (longlong)param_1 + 0x176c;
          uVar4 = func_0x0001803ab7a0(lVar9);
          if ((char)uVar4 != '\0') {
            plVar7 = (longlong *)func_0x0001803ab800(lVar9);
            uVar4 = (**(code **)(*plVar7 + 0x530))(plVar7);
            if ((char)uVar4 != '\0') {
              uVar5 = func_0x000180251f30(lVar9);
              uVar8 = (**(code **)(*param_1 + 0x5c8))(param_1,auStack_48);
              uVar4 = FUN_180c39e20(uVar8,uVar5,0);
              if ((char)uVar4 != '\0') {
                uVar5 = func_0x000180251f30();
                fVar11 = (float)FUN_180e15230(param_1[0x30d],0,uVar5,0,0,0);
                plVar7 = (longlong *)func_0x0001803ab800(lVar9);
                iVar2 = (**(code **)(*plVar7 + 0x208))(plVar7);
                if ((iVar2 == 4) &&
                   (fVar12 = (float)(**(code **)(*plVar6 + 0xbe8))(plVar6),
                   fVar11 <= fVar12 * _DAT_1829d7350)) {
                  pcVar1 = *(code **)(*plVar6 + 0xba8);
                  uVar5 = func_0x000180251f30(lVar9);
                  fVar12 = (float)(*pcVar1)(plVar6,uVar5);
                  uVar5 = func_0x0001803ab800(lVar9);
                  iVar2 = func_0x000181d544d0(uVar5);
                  if ((float)iVar2 < fVar12) {
                    param_1[0x2e7] = param_1[0x2e7] | 0x100000000;
                    return 0x100000001;
                  }
                }
                uVar4 = func_0x0001803df2a0(0x183c62828);
                if (fVar11 <= extraout_XMM0_Da) {
                  fVar11 = *(float *)(*(longlong *)(param_1[0x30e] + 0x4b98) + 0x70);
                  lVar9 = FUN_18026e850(param_1[0x30d]);
                  if ((lVar9 != 0) && (*(char *)(lVar9 + 0x1624) != '\0')) {
                    fVar11 = *(float *)(*(longlong *)(param_1[0x30e] + 0x4b98) + 0x74);
                  }
                  uVar4 = RandomFloat(0);
                  if (extraout_XMM0_Da_00 <= fVar11) {
                    uVar13 = func_0x00018026b910(0x183c62838);
                    FUN_180a0e320(aiStackX_8,*(undefined4 *)(param_1[2] + 0x38));
                    puVar10 = (undefined4 *)func_0x000180252080(auStackX_10,aiStackX_8,uVar13);
                    *(undefined4 *)((longlong)param_1 + 0x1894) = *puVar10;
                    param_1[0x2e6] = param_1[0x2e6] | 0x100000000;
                    return 0x100000001;
                  }
                }
              }
            }
          }
        }
      }
    }
  }
  return uVar4 & 0xffffffffffffff00;
}

