
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18084c450(undefined *object_address,float frame_argument)

{
  float fVar1;
  float fVar2;
  float fVar3;
  float fVar4;
  char cVar5;
  uint uVar6;
  int iVar7;
  undefined8 *puVar8;
  float *pfVar9;
  float *pfVar10;
  longlong *plVar11;
  undefined8 uVar12;
  longlong lVar13;
  uint uVar14;
  undefined1 uVar15;
  float fVar16;
  float fVar17;
  undefined4 uVar18;
  undefined4 uVar19;
  float fVar20;
  float fVar21;
  undefined8 uVar22;
  float fVar23;
  uint uVar24;
  undefined1 auStackX_8 [8];
  float fStack_c8;
  float fStack_c4;
  float fStack_c0;
  float fStack_b8;
  float fStack_b4;
  float fStack_b0;
  undefined8 uStack_a8;
  float fStack_a0;
  
  if (object_address[0x17b8] != '\0') {
    return;
  }
  FUN_180a0e320(auStackX_8,*(undefined4 *)(*(longlong *)(object_address + 0x10) + 0x38));
  fVar16 = (float)func_0x000180252070(auStackX_8,object_address + 0x1880);
  if ((fVar16 < *(float *)(*(longlong *)(object_address + 800) + 0xcb4)) ||
     ((lVar13 = *(longlong *)(object_address + 0x1868) + 0x10e0, lVar13 != 0 &&
      ((cVar5 = func_0x0001805576e0(lVar13), cVar5 != '\0' ||
       (lVar13 = func_0x000180545bf0(lVar13), lVar13 != 0)))))) {
    puVar8 = (undefined8 *)
             FUN_1807fd370(object_address,&uStack_a8,*(undefined2 *)(object_address + 0x1892));
    *(undefined8 *)(object_address + 0x17a8) = *puVar8;
    *(undefined4 *)(object_address + 0x17b0) = *(undefined4 *)(puVar8 + 1);
    *(undefined4 *)(object_address + 0x17b4) = *(undefined4 *)(object_address + 0x17a8);
    return;
  }
  lVar13 = FUN_180803e20(object_address);
  if ((lVar13 == 0) || (lVar13 = *(longlong *)(lVar13 + 0x10), lVar13 == 0)) {
    *(undefined4 *)(object_address + 0x176c) = 0xffffffff;
LAB_18084cc77:
    lVar13 = *(longlong *)(object_address + 0xef8);
    iVar7 = FUN_18064b2b0(lVar13,0);
    if (iVar7 < 0) {
      lVar13 = 0;
    }
    else {
      lVar13 = *(longlong *)((longlong)iVar7 * 0x20 + *(longlong *)(lVar13 + 0x70));
    }
    uStack_a8 = *(undefined8 *)(lVar13 + 0x20);
    fStack_a0 = *(float *)(lVar13 + 0x28);
    uVar22 = FUN_181d1c7f0(&uStack_a8);
    uVar18 = FUN_1825c8830(uVar22,*(undefined4 *)(object_address + 0x17ac),
                           *(undefined4 *)(*(longlong *)(object_address + 800) + 0x34c));
    *(undefined4 *)(object_address + 0x17ac) = uVar18;
    uVar18 = FUN_1825c8830(0,*(undefined4 *)(object_address + 0x17a8),
                           *(undefined4 *)(*(longlong *)(object_address + 800) + 0x34c));
    *(undefined4 *)(object_address + 0x17b4) = uVar18;
    *(undefined4 *)(object_address + 0x17a8) = uVar18;
    return;
  }
  uVar14 = *(uint *)(lVar13 + 0x10);
  uVar6 = 0x7fff;
  if (uVar14 != 0xffffffff) {
    uVar6 = uVar14 & 0x7fff;
  }
  uVar14 = ((uVar14 >> 0xf) - (*(uint *)(lVar13 + 0x30) & 1)) * 0x8000 | uVar6;
  *(uint *)(object_address + 0x176c) = uVar14;
  if (((((uVar14 == 0xffffffff) || (_DAT_1839cbf50 == 0)) || (uVar14 == 0xfffffffe)) ||
      ((lVar13 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)(uVar6 >> 9) * 8), lVar13 == 0 ||
       (lVar13 = (ulonglong)(uVar6 & 0x1ff) * 0x70 + lVar13, lVar13 == 0)))) ||
     (*(uint *)(lVar13 + 0x10) != uVar14)) goto LAB_18084cc77;
  FUN_180b7b780(*(undefined8 *)(object_address + 0x1868),&fStack_b8,0,0);
  uVar14 = *(uint *)(object_address + 0x176c);
  uVar22 = 0;
  if ((uVar14 == 0xffffffff) || (_DAT_1839cbf50 == 0)) {
LAB_18084c645:
    plVar11 = (longlong *)0x0;
  }
  else {
    if ((uVar14 == 0xfffffffe) ||
       ((lVar13 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar14 & 0x7fff) >> 9) * 8),
        lVar13 == 0 ||
        (puVar8 = (undefined8 *)((ulonglong)(uVar14 & 0x1ff) * 0x70 + lVar13),
        puVar8 == (undefined8 *)0x0)))) {
      puVar8 = (undefined8 *)0x0;
    }
    else if (*(uint *)(puVar8 + 2) != uVar14) {
      puVar8 = (undefined8 *)0x0;
    }
    if (puVar8 == (undefined8 *)0x0) goto LAB_18084c645;
    plVar11 = (longlong *)*puVar8;
  }
  pfVar9 = (float *)(**(code **)(*plVar11 + 0x610))(plVar11,&uStack_a8,&fStack_b8,1);
  uVar14 = *(uint *)(object_address + 0x176c);
  fStack_c0 = pfVar9[2] - fStack_b0;
  fStack_c4 = pfVar9[1] - fStack_b4;
  fStack_c8 = *pfVar9 - fStack_b8;
  if ((uVar14 == 0xffffffff) || (_DAT_1839cbf50 == 0)) {
LAB_18084c6df:
    plVar11 = (longlong *)0x0;
  }
  else {
    if ((uVar14 == 0xfffffffe) ||
       ((lVar13 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar14 & 0x7fff) >> 9) * 8),
        lVar13 == 0 ||
        (puVar8 = (undefined8 *)((ulonglong)(uVar14 & 0x1ff) * 0x70 + lVar13),
        puVar8 == (undefined8 *)0x0)))) {
      puVar8 = (undefined8 *)0x0;
    }
    else if (*(uint *)(puVar8 + 2) != uVar14) {
      puVar8 = (undefined8 *)0x0;
    }
    if (puVar8 == (undefined8 *)0x0) goto LAB_18084c6df;
    plVar11 = (longlong *)*puVar8;
  }
  cVar5 = (**(code **)(*plVar11 + 0x538))();
  if (cVar5 == '\0') {
    pfVar9 = &fStack_c8;
  }
  else {
    pfVar9 = (float *)&uStack_a8;
    fStack_a0 = fStack_c0 + *(float *)(_DAT_183c627e0 + 0x58);
    uStack_a8 = CONCAT44(fStack_c4 + 0.0,fStack_c8 + 0.0);
  }
  fVar16 = (float)FUN_181d1c6d0(pfVar9);
  uVar14 = *(uint *)(object_address + 0x176c);
  if ((uVar14 == 0xffffffff) || (_DAT_1839cbf50 == 0)) {
LAB_18084c791:
    uVar12 = 0;
  }
  else {
    if ((uVar14 == 0xfffffffe) ||
       ((lVar13 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar14 & 0x7fff) >> 9) * 8),
        lVar13 == 0 ||
        (puVar8 = (undefined8 *)((ulonglong)(uVar14 & 0x1ff) * 0x70 + lVar13),
        puVar8 == (undefined8 *)0x0)))) {
      puVar8 = (undefined8 *)0x0;
    }
    else if (*(uint *)(puVar8 + 2) != uVar14) {
      puVar8 = (undefined8 *)0x0;
    }
    if (puVar8 == (undefined8 *)0x0) goto LAB_18084c791;
    uVar12 = *puVar8;
  }
  pfVar9 = (float *)FUN_180e1cb90(uVar12);
  pfVar10 = (float *)FUN_180e1cb90(object_address);
  fStack_a0 = pfVar9[2] - pfVar10[2];
  uStack_a8 = CONCAT44(pfVar9[1] - pfVar10[1],*pfVar9 - *pfVar10);
  fVar17 = (float)FUN_181d1c7f0(&uStack_a8);
  uVar14 = _DAT_1829d74a0;
  fVar20 = *(float *)(object_address + 0x174c);
  if (((*(float *)(object_address + 0x1740) == fVar20) &&
      (*(float *)(object_address + 0x1744) == *(float *)(object_address + 0x1750))) &&
     (*(float *)(object_address + 0x1748) == *(float *)(object_address + 0x1754))) {
    uVar6 = *(uint *)(_DAT_183c627c0 + 0x58);
    uVar24 = uVar6 ^ _DAT_1829d74a0;
    uVar18 = RandomFloat(uVar24,uVar6);
    *(undefined4 *)(object_address + 0x1744) = uVar18;
    uVar18 = RandomFloat(uVar24,uVar6);
    *(undefined4 *)(object_address + 0x1740) = uVar18;
    uVar18 = *(undefined4 *)(_DAT_183c627d0 + 0x58);
    uVar19 = FUN_1825c8830(*(undefined4 *)(object_address + 0x1744),
                           *(undefined4 *)(object_address + 0x1750),uVar18);
    *(undefined4 *)(object_address + 0x1750) = uVar19;
    fVar20 = (float)FUN_1825c8830(*(undefined4 *)(object_address + 0x1740),
                                  *(undefined4 *)(object_address + 0x174c),uVar18);
    *(float *)(object_address + 0x174c) = fVar20;
  }
  fVar4 = _DAT_1829d7420;
  fVar3 = _DAT_1829d73dc;
  fVar2 = _DAT_1829d73d4;
  fVar23 = *(float *)(object_address + 0x17b4);
  fVar1 = *(float *)(*(longlong *)(object_address + 800) + 0x34c);
  if (fVar16 - fVar23 <= fVar1) {
    if (fVar16 - fVar23 < (float)((uint)fVar1 ^ uVar14)) {
      fVar16 = fVar23 - fVar1;
    }
  }
  else {
    fVar16 = fVar23 + fVar1;
  }
  *(float *)(object_address + 0x17b4) = fVar16;
  fVar23 = *(float *)(object_address + 0x17ac);
  fVar17 = fVar17 + *(float *)(object_address + 0x1750);
  fVar1 = *(float *)(*(longlong *)(object_address + 800) + 0x34c);
  if ((fVar23 < fVar4) || (fVar2 < fVar23)) {
    fVar21 = (float)func_0x0001828dbf9c(fVar23 * _DAT_1829d72fc + _DAT_1829d7330);
    fVar23 = fVar23 - fVar21 * fVar3;
    if (fVar23 <= fVar4) {
      fVar23 = fVar4;
    }
    if (fVar2 <= fVar23) {
      fVar23 = fVar2;
    }
  }
  if (fVar23 < 0.0) {
    fVar23 = fVar23 + fVar3;
  }
  if ((fVar17 < fVar4) || (fVar2 < fVar17)) {
    fVar21 = (float)func_0x0001828dbf9c(fVar17 * _DAT_1829d72fc + _DAT_1829d7330);
    fVar17 = fVar17 - fVar21 * fVar3;
    if (fVar17 <= fVar4) {
      fVar17 = fVar4;
    }
    if (fVar2 <= fVar17) {
      fVar17 = fVar2;
    }
  }
  if (fVar17 < 0.0) {
    fVar17 = fVar17 + fVar3;
  }
  uVar18 = func_0x00018064a440(object_address);
  fVar17 = (float)func_0x0001807e55d0(fVar1 * _DAT_1829d7388,fVar23,fVar17,uVar18);
  if (fVar17 != fVar23) {
    *(float *)(object_address + 0x17ac) = fVar17;
  }
  *(float *)(object_address + 0x17a8) = fVar20 + fVar16;
  uVar14 = *(uint *)(object_address + 0x176c);
  if (uVar14 == 0xffffffff) {
    return;
  }
  if (_DAT_1839cbf50 == 0) {
    return;
  }
  if (uVar14 == 0xfffffffe) {
    return;
  }
  lVar13 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar14 & 0x7fff) >> 9) * 8);
  if (lVar13 == 0) {
    return;
  }
  lVar13 = (ulonglong)(uVar14 & 0x1ff) * 0x70 + lVar13;
  if (lVar13 == 0) {
    return;
  }
  if (*(uint *)(lVar13 + 0x10) != uVar14) {
    return;
  }
  if ((object_address[0x1730] & 1) == 0) {
    return;
  }
  cVar5 = (**(code **)(**(longlong **)
                         ((ulonglong)(uVar14 & 0x1ff) * 0x70 +
                         *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar14 & 0x7fff) >> 9) * 8)) +
                      0x538))();
  uVar15 = 0;
  if (cVar5 == '\0') goto LAB_18084cba7;
  uVar14 = *(uint *)(object_address + 0x176c);
  if ((uVar14 == 0xffffffff) || (_DAT_1839cbf50 == 0)) {
LAB_18084cb67:
    plVar11 = (longlong *)0x0;
  }
  else {
    if ((uVar14 == 0xfffffffe) ||
       ((lVar13 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar14 & 0x7fff) >> 9) * 8),
        lVar13 == 0 ||
        (plVar11 = (longlong *)((ulonglong)(uVar14 & 0x1ff) * 0x70 + lVar13),
        plVar11 == (longlong *)0x0)))) {
      plVar11 = (longlong *)0x0;
    }
    else if (*(uint *)(plVar11 + 2) != uVar14) {
      plVar11 = (longlong *)0x0;
    }
    if ((((plVar11 == (longlong *)0x0) ||
         (plVar11 = (longlong *)*plVar11, plVar11 == (longlong *)0x0)) ||
        (cVar5 = (**(code **)(*plVar11 + 0x538))(plVar11), cVar5 == '\0')) ||
       (cVar5 = (**(code **)(*plVar11 + 0xcd8))(plVar11), cVar5 != '\0')) goto LAB_18084cb67;
  }
  if (plVar11[0x3e0] == 0) {
    lVar13 = *(longlong *)(*(longlong *)(object_address + 0x1870) + 0x4b98);
    fVar16 = (float)RandomFloat(0,_DAT_1829d7354);
    uVar15 = 0;
    if (fVar16 < *(float *)(lVar13 + 0x48)) {
      uVar15 = 1;
    }
  }
LAB_18084cba7:
  uVar14 = *(uint *)(object_address + 0x176c);
  if ((uVar14 != 0xffffffff) && (_DAT_1839cbf50 != 0)) {
    if ((uVar14 == 0xfffffffe) ||
       ((lVar13 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar14 & 0x7fff) >> 9) * 8),
        lVar13 == 0 ||
        (puVar8 = (undefined8 *)((ulonglong)(uVar14 & 0x1ff) * 0x70 + lVar13),
        puVar8 == (undefined8 *)0x0)))) {
      puVar8 = (undefined8 *)0x0;
    }
    else if (*(uint *)(puVar8 + 2) != uVar14) {
      puVar8 = (undefined8 *)0x0;
    }
    if (puVar8 != (undefined8 *)0x0) {
      uVar22 = *puVar8;
    }
  }
  uStack_a8 = *(undefined8 *)(object_address + 0x17a8);
  fStack_a0 = *(float *)(object_address + 0x17b0);
  puVar8 = (undefined8 *)
           FUN_1808036d0(*(undefined8 *)(object_address + 0x1870),&fStack_b8,&uStack_a8,uVar22,
                         uVar15);
  *(undefined8 *)(object_address + 0x17a8) = *puVar8;
  *(undefined4 *)(object_address + 0x17b0) = *(undefined4 *)(puVar8 + 1);
  return;
}

