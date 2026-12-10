
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_180830af0(longlong param_1)

{
  char cVar1;
  undefined8 uVar2;
  longlong *plVar3;
  undefined8 uVar4;
  char *pcVar5;
  float *pfVar6;
  longlong lVar7;
  float extraout_XMM0_Da;
  undefined4 uVar8;
  float fVar9;
  float extraout_XMM0_Da_00;
  float extraout_XMM0_Da_01;
  float fVar10;
  undefined4 auStackX_10 [2];
  undefined1 auStackX_18 [8];
  undefined1 auStackX_20 [8];
  float fStack_a8;
  float fStack_a4;
  float fStack_a0;
  float fStack_98;
  float fStack_94;
  float fStack_90;
  float fStack_88;
  float fStack_84;
  float fStack_80;
  undefined1 auStack_78 [96];
  
  if (((((*(int *)(_DAT_183c62880 + 0x58) < 0) || (*(char *)(_DAT_183c62870 + 0x58) == '\0')) &&
       (*(int *)(_DAT_183c62880 + 0x58) < 1)) &&
      ((*(longlong *)(param_1 + 0x1868) == 0 ||
       (cVar1 = func_0x000180e202f0(*(longlong *)(param_1 + 0x1868),0xe), cVar1 == '\0')))) &&
     ((lVar7 = *(longlong *)(param_1 + 0x1868) + 0x10e0, lVar7 == 0 ||
      ((cVar1 = func_0x0001805576e0(lVar7), cVar1 == '\0' &&
       (lVar7 = func_0x000180545bf0(lVar7), lVar7 == 0)))))) {
    uVar2 = FUN_180542580(*(longlong *)(param_1 + 0x1868) + 0x10e0,0x15);
    lVar7 = FUN_1828cef50(uVar2,0,0x1838be2a0,0x18391b420,0);
    if ((lVar7 != 0) && (*(char *)(lVar7 + 0x1624) == '\0')) {
      FUN_1825cfc40(param_1 + 0x17a8,&fStack_88,0,0);
      cVar1 = func_0x0001803ab7a0(param_1 + 0x176c);
      if (cVar1 != '\0') {
        plVar3 = (longlong *)func_0x0001803ab800(param_1 + 0x176c);
        cVar1 = (**(code **)(*plVar3 + 0x538))(plVar3);
        if (cVar1 != '\0') {
          uVar2 = func_0x0001805efdd0(param_1);
          cVar1 = func_0x0001803ab640(param_1 + 0x176c,uVar2);
          if (cVar1 != '\0') {
            fVar10 = *(float *)(_DAT_183c62800 + 0x58);
            uVar2 = func_0x000180d34560(param_1);
            FUN_180804160(uVar2);
            if (extraout_XMM0_Da < 0.0) {
              return 0;
            }
            if (extraout_XMM0_Da < fVar10) {
              return 0;
            }
          }
        }
        uVar2 = func_0x000180251f30(param_1 + 0x176c);
        uVar4 = (**(code **)(**(longlong **)(param_1 + 0x1868) + 0x5c8))
                          (*(longlong **)(param_1 + 0x1868),auStack_78);
        cVar1 = FUN_180c39e20(uVar4,uVar2,0);
        if (cVar1 != '\0') {
          FUN_180a0e320(auStackX_10,*(undefined4 *)(*(longlong *)(param_1 + 0x10) + 0x38));
          *(undefined4 *)(param_1 + 0x1768) = auStackX_10[0];
        }
        uVar8 = func_0x00018026b910(0x183c627e8);
        uVar2 = func_0x000180252080(auStackX_20,param_1 + 0x1768,uVar8);
        FUN_180a0e320(auStackX_18,*(undefined4 *)(*(longlong *)(param_1 + 0x10) + 0x38));
        pcVar5 = (char *)func_0x0001802539c0(uVar2,auStackX_10,auStackX_18);
        if (*pcVar5 != -1) {
          fVar9 = (float)func_0x00018026b910(0x183c627a8);
          FUN_180b7b780(*(undefined8 *)(param_1 + 0x1868),&fStack_98,0,0);
          plVar3 = (longlong *)func_0x0001803ab800(param_1 + 0x176c);
          pfVar6 = (float *)(**(code **)(*plVar3 + 0x610))(plVar3,auStack_78,&fStack_98,1);
          fStack_94 = pfVar6[1] - fStack_94;
          fStack_90 = pfVar6[2] - fStack_90;
          fStack_98 = *pfVar6 - fStack_98;
          fVar10 = fStack_94 * fStack_94 + fStack_90 * fStack_90 + fStack_98 * fStack_98;
          fStack_a8 = fStack_98;
          fStack_a4 = fStack_94;
          fStack_a0 = fStack_90;
          if (fVar10 < 0.0) {
            FUN_1828dc018(fVar10);
            fVar10 = extraout_XMM0_Da_00;
          }
          else {
            fVar10 = SQRT(fVar10);
          }
          if ((fVar10 < _DAT_1829d72ec) || (_DAT_1829d73f0 < fVar10)) {
            if (fVar10 == 0.0) {
              fStack_a8 = 0.0;
              fStack_a4 = 0.0;
              fStack_a0 = 0.0;
            }
            else {
              FUN_1825d1130(&fStack_a8);
            }
          }
          else {
            fVar10 = _DAT_1829d7354 / fVar10;
            fStack_a8 = fStack_98 * fVar10;
            fStack_a4 = fStack_94 * fVar10;
            fStack_a0 = fStack_90 * fVar10;
          }
          if (fVar9 <= fStack_84 * fStack_a4 + fStack_80 * fStack_a0 + fStack_88 * fStack_a8) {
            *(ulonglong *)(param_1 + 0x1730) = *(ulonglong *)(param_1 + 0x1730) | 1;
            fVar10 = fStack_a4 * fStack_a4 + fStack_a0 * fStack_a0 + fStack_a8 * fStack_a8;
            if (fVar10 < 0.0) {
              fVar10 = (float)FUN_1828dc018(fVar10);
            }
            else {
              fVar10 = SQRT(fVar10);
            }
            FUN_18026eb10(lVar7);
            if (extraout_XMM0_Da_01 * _DAT_1829d7330 < fVar10) {
              *(ulonglong *)(param_1 + 0x1730) = *(ulonglong *)(param_1 + 0x1730) | 0x800;
            }
            return 1;
          }
        }
      }
    }
  }
  return 0;
}

