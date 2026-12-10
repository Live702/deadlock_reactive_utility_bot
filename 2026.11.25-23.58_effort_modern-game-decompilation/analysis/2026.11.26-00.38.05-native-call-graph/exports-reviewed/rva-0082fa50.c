
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18082fa50(longlong param_1)

{
  uint uVar1;
  undefined8 uVar2;
  float fVar3;
  char cVar4;
  int iVar5;
  float *pfVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  longlong lVar9;
  longlong lVar10;
  float *pfVar11;
  char *pcVar12;
  longlong lVar13;
  undefined4 uVar14;
  float fVar15;
  float fVar16;
  float fVar17;
  float fVar18;
  float fVar19;
  undefined1 auStackX_10 [8];
  undefined1 auStackX_18 [8];
  undefined1 auStackX_20 [8];
  float fStack_108;
  float fStack_104;
  float fStack_100;
  float fStack_f8;
  float fStack_f4;
  float fStack_f0;
  undefined8 uStack_e8;
  float fStack_e0;
  float fStack_d8;
  float fStack_d4;
  float fStack_d0;
  float fStack_c8;
  float fStack_c4;
  float fStack_c0;
  undefined1 auStack_bc [132];
  
  if (*(char *)(_DAT_183c62890 + 0x58) != '\0') {
    return;
  }
  pfVar6 = (float *)FUN_180e1cb90();
  if (((*pfVar6 != *(float *)(param_1 + 0x1784)) || (pfVar6[1] != *(float *)(param_1 + 0x1788))) ||
     (pfVar6[2] != *(float *)(param_1 + 0x178c))) {
    puVar7 = (undefined8 *)FUN_180e1cb90(param_1);
    *(undefined8 *)(param_1 + 0x1784) = *puVar7;
    *(undefined4 *)(param_1 + 0x178c) = *(undefined4 *)(puVar7 + 1);
    *(undefined1 *)(param_1 + 0xd50) = 1;
  }
  if ((*(ulonglong *)(param_1 + 0x1730) & 0x100000000000) != 0) {
    return;
  }
  cVar4 = (**(code **)(**(longlong **)(param_1 + 0x1868) + 0x530))();
  if (cVar4 == '\0') {
    return;
  }
  cVar4 = FUN_18081a210(param_1);
  if (cVar4 == '\0') {
    return;
  }
  FUN_180801fb0(param_1,&fStack_d8);
  if (((fStack_d8 == 0.0) && (fStack_d4 == 0.0)) && (fStack_d0 == 0.0)) {
    return;
  }
  lVar13 = 0;
  *(undefined8 *)(param_1 + 0x1724) = 0;
  fStack_e0 = 0.0;
  uStack_e8 = CONCAT44(fStack_d4,fStack_d8);
  fVar15 = fStack_d4 * fStack_d4 + 0.0 + fStack_d8 * fStack_d8;
  if (fVar15 < 0.0) {
    fVar15 = (float)FUN_1828dc018(fVar15);
  }
  else {
    fVar15 = SQRT(fVar15);
  }
  fVar19 = _DAT_1829d72ec;
  if ((fVar15 < _DAT_1829d72ec) || (_DAT_1829d73f0 < fVar15)) {
    if (fVar15 == 0.0) {
      uStack_e8 = 0;
    }
    else {
      FUN_1825d1130(&uStack_e8);
    }
  }
  else {
    fVar15 = _DAT_1829d7354 / fVar15;
    fStack_e0 = fVar15 * 0.0;
    uStack_e8 = CONCAT44(fStack_d4 * fVar15,fStack_d8 * fVar15);
  }
  FUN_1825cfc40(param_1 + 0x17a8,&fStack_108,&fStack_f8,0);
  fVar18 = fStack_104;
  fVar15 = fStack_108;
  fStack_100 = 0.0;
  fVar16 = fStack_104 * fStack_104 + 0.0 + fStack_108 * fStack_108;
  if (fVar16 < 0.0) {
    fVar16 = (float)FUN_1828dc018(fVar16);
  }
  else {
    fVar16 = SQRT(fVar16);
  }
  if ((fVar16 < fVar19) || (_DAT_1829d73f0 < fVar16)) {
    if (fVar16 == 0.0) {
      fStack_108 = 0.0;
      fStack_104 = 0.0;
    }
    else {
      FUN_1825d1130(&fStack_108);
    }
  }
  else {
    fVar16 = _DAT_1829d7354 / fVar16;
    fStack_108 = fVar15 * fVar16;
    fStack_104 = fVar18 * fVar16;
    fStack_100 = fVar16 * 0.0;
  }
  fVar3 = fStack_f4;
  fVar16 = fStack_f8;
  fVar18 = fStack_104;
  fVar15 = fStack_108;
  fStack_f0 = 0.0;
  fVar17 = fStack_f4 * fStack_f4 + 0.0 + fStack_f8 * fStack_f8;
  if (fVar17 < 0.0) {
    fVar17 = (float)FUN_1828dc018(fVar17);
  }
  else {
    fVar17 = SQRT(fVar17);
  }
  if ((fVar17 < fVar19) || (_DAT_1829d73f0 < fVar17)) {
    if (fVar17 == 0.0) {
      fStack_f8 = 0.0;
      fStack_f4 = 0.0;
      fVar19 = 0.0;
    }
    else {
      FUN_1825d1130(&fStack_f8);
      fVar18 = fStack_104;
      fVar19 = fStack_f0;
      fVar15 = fStack_108;
    }
  }
  else {
    fVar17 = _DAT_1829d7354 / fVar17;
    fStack_f8 = fVar16 * fVar17;
    fStack_f4 = fVar3 * fVar17;
    fStack_f0 = fVar17 * 0.0;
    fVar19 = fStack_f0;
  }
  fVar18 = fVar18 * uStack_e8._4_4_ + fStack_100 * fStack_e0 + fVar15 * (float)uStack_e8;
  fVar15 = uStack_e8._4_4_ * fStack_f4 + fVar19 * fStack_e0 + fStack_f8 * (float)uStack_e8;
  *(float *)(param_1 + 0x1728) = fVar15;
  *(float *)(param_1 + 0x1724) = fVar18;
  if (fVar18 <= 0.0) {
    if (fVar18 < 0.0) {
      *(ulonglong *)(param_1 + 0x1730) = *(ulonglong *)(param_1 + 0x1730) | 0x10;
    }
  }
  else {
    *(ulonglong *)(param_1 + 0x1730) = *(ulonglong *)(param_1 + 0x1730) | 8;
  }
  if (fVar15 <= 0.0) {
    if (fVar15 < 0.0) {
      *(ulonglong *)(param_1 + 0x1730) = *(ulonglong *)(param_1 + 0x1730) | 0x400;
    }
  }
  else {
    *(ulonglong *)(param_1 + 0x1730) = *(ulonglong *)(param_1 + 0x1730) | 0x200;
  }
  if ((*(byte *)(param_1 + 0x17c8) & 1) != 0) {
    return;
  }
  plVar8 = (longlong *)func_0x0001805f2c50(param_1);
  plVar8 = (longlong *)(**(code **)(*plVar8 + 0x20))(plVar8,0);
  lVar9 = (**(code **)(*plVar8 + 0xa0))(plVar8);
  if (lVar9 == 0) {
    return;
  }
  lVar9 = (**(code **)(*plVar8 + 0xa0))(plVar8);
  if ((*(int *)(lVar9 + 0x10) - 1U & 0xfffffffd) != 0) {
    return;
  }
  uVar2 = *(undefined8 *)(param_1 + 0x1868);
  lVar9 = (**(code **)(*plVar8 + 0xb8))(plVar8,&fStack_c8);
  lVar10 = FUN_180e1cb90(param_1);
  fVar15 = (float)FUN_180b7ad30(uVar2);
  if (*(float *)(lVar9 + 8) <= fVar15 + *(float *)(lVar10 + 8)) {
    return;
  }
  *(undefined1 *)(param_1 + 0x17b8) = 1;
  pfVar6 = (float *)(**(code **)(*plVar8 + 0xb8))(plVar8,auStack_bc);
  pfVar11 = (float *)FUN_180e1cb90(param_1);
  fStack_c0 = pfVar6[2] - pfVar11[2];
  fStack_c4 = pfVar6[1] - pfVar11[1];
  fStack_c8 = *pfVar6 - *pfVar11;
  uVar14 = FUN_181d1c7f0(&fStack_c8);
  *(undefined4 *)(param_1 + 0x17ac) = uVar14;
  lVar9 = *(longlong *)(param_1 + 0xef8);
  iVar5 = FUN_18064b2b0(lVar9,0);
  if (iVar5 < 0) {
    lVar9 = 0;
  }
  else {
    lVar9 = *(longlong *)((longlong)iVar5 * 0x20 + *(longlong *)(lVar9 + 0x70));
  }
  lVar10 = (**(code **)(**(longlong **)(param_1 + 0x1868) + 0x648))();
  if (lVar10 == 0) {
    pcVar12 = (char *)func_0x0001802539c0(lVar9 + 0x2c,auStackX_10,&DAT_1829c8970);
    if ('\0' < *pcVar12) {
      uVar1 = *(uint *)(lVar9 + 8);
      if ((uVar1 != 0xffffffff) && (_DAT_1839cbf50 != 0)) {
        if ((uVar1 == 0xfffffffe) ||
           ((lVar10 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar1 & 0x7fff) >> 9) * 8),
            lVar10 == 0 ||
            (plVar8 = (longlong *)((ulonglong)(uVar1 & 0x1ff) * 0x70 + lVar10),
            plVar8 == (longlong *)0x0)))) {
          plVar8 = (longlong *)0x0;
        }
        else if (*(uint *)(plVar8 + 2) != uVar1) {
          plVar8 = (longlong *)0x0;
        }
        if (plVar8 != (longlong *)0x0) {
          lVar13 = *plVar8;
        }
      }
      FUN_180a0e320(auStackX_20,*(undefined4 *)(*(longlong *)(lVar13 + 0x10) + 0x38));
      pcVar12 = (char *)func_0x0001802539c0(lVar9 + 0x2c,auStackX_18,auStackX_20);
      if (*pcVar12 == -1) goto LAB_18083009f;
    }
    cVar4 = FUN_1807e4140(param_1);
    if (cVar4 == '\0') {
      return;
    }
  }
LAB_18083009f:
  *(ulonglong *)(param_1 + 0x1738) = *(ulonglong *)(param_1 + 0x1738) | 0x1000000000000;
  *(undefined4 *)(lVar9 + 0x2c) = _DAT_1829c8970;
  return;
}

