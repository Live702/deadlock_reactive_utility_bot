
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

float FUN_1807ff430(undefined *object_address,uint candidate_handle)

{
  undefined1 uVar1;
  uint uVar2;
  longlong lVar3;
  undefined *puVar4;
  bool bVar5;
  bool bVar6;
  char cVar7;
  char cVar8;
  int iVar9;
  int iVar10;
  undefined4 uVar11;
  undefined8 *puVar12;
  float *pfVar13;
  undefined8 uVar14;
  undefined8 uVar15;
  char *pcVar16;
  longlong *plVar17;
  longlong lVar18;
  uint uVar19;
  longlong *plVar20;
  bool bVar21;
  float fVar22;
  float fVar23;
  float fVar24;
  float fVar25;
  float fVar26;
  float fVar27;
  float afStackX_10 [2];
  int iStackX_18;
  undefined4 uStackX_1c;
  int iStackX_20;
  undefined4 uStackX_24;
  float fStack_c8;
  float fStack_c4;
  float fStack_c0;
  undefined1 auStack_bc [124];
  
  fVar27 = 0.0;
  if (candidate_handle == 0xffffffff) {
    return 0.0;
  }
  if (_DAT_1839cbf50 == 0) {
    return 0.0;
  }
  if (((candidate_handle == 0xfffffffe) ||
      (lVar18 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((candidate_handle & 0x7fff) >> 9) * 8),
      lVar18 == 0)) ||
     (plVar17 = (longlong *)((ulonglong)(candidate_handle & 0x1ff) * 0x70 + lVar18),
     plVar17 == (longlong *)0x0)) {
    plVar17 = (longlong *)0x0;
  }
  else if (*(uint *)(plVar17 + 2) != candidate_handle) {
    plVar17 = (longlong *)0x0;
  }
  if (plVar17 == (longlong *)0x0) {
    return 0.0;
  }
  plVar17 = (longlong *)*plVar17;
  if (plVar17 == (longlong *)0x0) {
    return 0.0;
  }
  afStackX_10[0] = (float)candidate_handle;
  cVar7 = (**(code **)(*plVar17 + 0x530))(plVar17);
  if (cVar7 == '\0') {
    return 0.0;
  }
  cVar7 = (**(code **)(*plVar17 + 0x538))(plVar17);
  plVar20 = (longlong *)0x0;
  if ((cVar7 != '\0') && (cVar7 = (**(code **)(*plVar17 + 0xcd8))(plVar17), cVar7 == '\0')) {
    plVar20 = plVar17;
  }
  iVar9 = (**(code **)(*plVar17 + 0x208))(plVar17);
  if ((iVar9 == 1) && (plVar20 != (longlong *)0x0)) {
    bVar21 = true;
    iVar9 = (**(code **)(*plVar17 + 0x208))(plVar17);
LAB_1807ff54d:
    cVar7 = (**(code **)(*plVar20 + 0xc80))(plVar20);
    if (cVar7 == '\0') {
      bVar6 = true;
      goto LAB_1807ff565;
    }
  }
  else {
    iVar9 = (**(code **)(*plVar17 + 0x208))(plVar17);
    bVar21 = false;
    if (plVar20 != (longlong *)0x0) goto LAB_1807ff54d;
  }
  bVar6 = false;
LAB_1807ff565:
  lVar18 = *(longlong *)(object_address + 0x4b98);
  iVar10 = func_0x000181d544d0(plVar17);
  lVar3 = *(longlong *)(object_address + 0x4b98);
  bVar5 = (float)iVar10 <= *(float *)(lVar18 + 0x1c);
  iStackX_18 = CONCAT31(iStackX_18._1_3_,bVar5);
  if (bVar5) {
    fVar24 = *(float *)(lVar3 + 0x20);
  }
  else {
    fVar24 = 0.0;
  }
  if (bVar21) {
    fVar26 = *(float *)(lVar3 + 0x24);
  }
  else {
    fVar26 = 0.0;
  }
  fVar24 = fVar26 * *(float *)(lVar3 + 0x28) * fVar24;
  fVar24 = fVar24 * fVar24;
  (**(code **)(**(longlong **)(object_address + 0x18) + 0x5c8))
            (*(longlong **)(object_address + 0x18),&fStack_c8);
  puVar12 = (undefined8 *)(**(code **)(*plVar17 + 0x5c8))(plVar17,auStack_bc);
  fStack_c8 = fStack_c8 - (float)*puVar12;
  fStack_c4 = fStack_c4 - (float)((ulonglong)*puVar12 >> 0x20);
  fVar26 = fStack_c4 * fStack_c4 + fStack_c8 * fStack_c8 +
           (fStack_c0 - *(float *)(puVar12 + 1)) * (fStack_c0 - *(float *)(puVar12 + 1));
  if ((fVar24 < fVar26) ||
     ((((bVar21 && (plVar20 != (longlong *)0x0)) && (*(char *)((longlong)plVar20 + 0xec4) != '\0'))
      || ((cVar7 = func_0x000180e202f0(plVar17,0x28), cVar7 != '\0' ||
          (cVar7 = func_0x000180e202f0(plVar17,0x29), cVar7 != '\0')))))) {
    return 0.0;
  }
  fVar22 = _DAT_1829d7380;
  if (bVar21) {
    fVar22 = *(float *)(*(longlong *)(object_address + 0x4b98) + 0x14) * _DAT_1829d7380;
  }
  if (bVar6) {
    fVar22 = fVar22 * *(float *)(*(longlong *)(object_address + 0x4b98) + 0x18);
  }
  uVar1 = *(undefined1 *)(*(longlong *)(object_address + 0x18) + 0x348);
  cVar7 = FUN_1807de300(0x183c62af0,*(undefined4 *)(object_address + 0x4990),uVar1);
  func_0x000180c361a0(uVar1);
  cVar8 = FUN_1807de300(0x183c62af0,*(undefined4 *)(object_address + 0x4990));
  fVar25 = _DAT_1829d7354;
  if ((char)iStackX_18 == '\0') {
    fVar23 = 0.0;
  }
  else {
    fVar23 = fVar22 * _DAT_1829d7330;
  }
  fVar23 = (_DAT_1829d7354 - fVar26 / fVar24) * fVar22 + fVar22 + fVar23;
  fVar26 = (float)FUN_180803540(object_address,4);
  fVar24 = _DAT_1829d7394;
  if ((_DAT_1829d7388 < fVar26) && (iVar9 == 4)) {
    fVar23 = fVar23 + fVar22;
  }
  if ((cVar7 != '\0') && (!bVar21)) {
    fVar23 = fVar23 + fVar22;
  }
  if ((cVar8 != '\0') && (bVar21)) {
    fVar23 = fVar23 + fVar22;
  }
  lVar18 = *(longlong *)(object_address + 0x18) + 0x10e0;
  if ((lVar18 != 0) &&
     (((cVar7 = func_0x0001805576e0(lVar18), cVar7 != '\0' ||
       (lVar18 = func_0x000180545bf0(lVar18), lVar18 != 0)) && (bVar21)))) {
    fVar23 = fVar23 + fVar22 * fVar24;
  }
  iVar9 = (**(code **)(*plVar17 + 0x208))(plVar17);
  if (iVar9 == 0x15) {
    fVar23 = fVar23 + fVar22;
  }
  iVar9 = FUN_1807f8c60(object_address + 0x49a8,afStackX_10);
  if ((-1 < iVar9) && (iVar9 < *(int *)(object_address + 0x49d0))) {
    if ((*(uint *)(object_address + 0x49d4) & 0x7fffffff) == 0) {
      lVar18 = 0;
    }
    else {
      lVar18 = *(longlong *)(object_address + 0x49d8);
    }
    if (-2 < *(int *)(lVar18 + 8 + (longlong)iVar9 * 0xc)) {
      pfVar13 = (float *)func_0x0001807eee60(object_address + 0x49a8,iVar9);
      FUN_180a0e320(afStackX_10,
                    *(undefined4 *)
                     (*(longlong *)(*(longlong *)(object_address + 0x18) + 0x10) + 0x38));
      fVar26 = *(float *)(*(longlong *)(object_address + 0x4b98) + 0x88);
      fVar25 = fVar25 - (afStackX_10[0] - *pfVar13) / fVar26;
      if (fVar25 <= 0.0) {
        fVar25 = 0.0;
      }
      if (fVar26 <= fVar25) {
        fVar25 = fVar26;
      }
      fVar23 = fVar23 + fVar25;
    }
  }
  if (bVar21) {
    afStackX_10[0] = (float)(uint)*(byte *)(*(longlong *)(object_address + 0x18) + 0x348);
    FUN_180857fc0(afStackX_10,&iStackX_18);
    FUN_18085ba00(afStackX_10,&iStackX_20);
LAB_1807ff8b0:
    if (iStackX_18 != iStackX_20) {
      lVar18 = FUN_181d1b2e0();
      if ((((lVar18 != 0) &&
           (plVar17 = (longlong *)FUN_180b33650(lVar18), plVar17 != (longlong *)0x0)) &&
          ((cVar7 = (**(code **)(*plVar17 + 0x538))(plVar17), cVar7 != '\0' &&
           (((cVar7 = (**(code **)(*plVar17 + 0xcd8))(plVar17), cVar7 == '\0' &&
             (cVar7 = (**(code **)(*plVar17 + 0xc80))(plVar17), cVar7 != '\0')) &&
            (puVar4 = (undefined *)plVar17[0x3e0], puVar4 != (undefined *)0x0)))))) &&
         ((puVar4 != object_address &&
          (cVar7 = (**(code **)(*plVar17 + 0x530))(plVar17), cVar7 != '\0')))) {
        lVar18 = func_0x0001805efdd0(*(undefined8 *)(puVar4 + 0x4b90));
        if ((lVar18 == 0) || (lVar18 = *(longlong *)(lVar18 + 0x10), lVar18 == 0)) {
          uVar19 = 0xffffffff;
        }
        else {
          uVar2 = *(uint *)(lVar18 + 0x10);
          uVar19 = 0x7fff;
          if (uVar2 != 0xffffffff) {
            uVar19 = uVar2 & 0x7fff;
          }
          uVar19 = ((uVar2 >> 0xf) - (*(uint *)(lVar18 + 0x30) & 1)) * 0x8000 | uVar19;
        }
        if (uVar19 == candidate_handle) {
          fVar23 = fVar23 - (fVar22 + fVar22);
          goto LAB_1807ffa05;
        }
      }
      do {
        do {
          if (iStackX_18 == *(int *)(_DAT_183823e00 + 0x10)) goto LAB_1807ff8b0;
          cVar7 = '\x01';
          if (iStackX_18 < *(int *)(_DAT_183823e00 + 0x10)) {
            cVar7 = -1;
          }
          if (-1 < cVar7) goto LAB_1807ff8b0;
          iStackX_18 = iStackX_18 + 1;
        } while (((*(int *)(_DAT_183823e00 + 0x10) <= iStackX_18) ||
                 (lVar18 = FUN_181d1b2e0(), lVar18 == 0)) ||
                (lVar18 = FUN_180b33650(lVar18), lVar18 == 0));
        uVar14 = func_0x000181ce6390(lVar18);
        cVar7 = func_0x000181ce84e0(&uStackX_1c,uVar14,lVar18);
      } while (cVar7 == '\0');
      goto LAB_1807ff8b0;
    }
  }
LAB_1807ffa05:
  iVar9 = 0;
  afStackX_10[0] = (float)(uint)*(byte *)(*(longlong *)(object_address + 0x18) + 0x348);
  FUN_180857fc0(afStackX_10,&iStackX_18);
  FUN_18085ba00(afStackX_10,&iStackX_20);
LAB_1807ffa37:
  if (iStackX_18 != iStackX_20) {
    lVar18 = FUN_181d1b2e0();
    if (lVar18 == 0) {
      plVar17 = (longlong *)0x0;
    }
    else {
      plVar17 = (longlong *)FUN_180b33650(lVar18);
    }
    (**(code **)(*plVar17 + 0x530))();
    do {
      do {
        if (iStackX_18 == *(int *)(_DAT_183823e00 + 0x10)) goto LAB_1807ffa37;
        cVar7 = '\x01';
        if (iStackX_18 < *(int *)(_DAT_183823e00 + 0x10)) {
          cVar7 = -1;
        }
        if (-1 < cVar7) goto LAB_1807ffa37;
        iStackX_18 = iStackX_18 + 1;
      } while (((*(int *)(_DAT_183823e00 + 0x10) <= iStackX_18) ||
               (lVar18 = FUN_181d1b2e0(), lVar18 == 0)) ||
              (lVar18 = FUN_180b33650(lVar18), lVar18 == 0));
      uVar14 = func_0x000181ce6390(lVar18);
      cVar7 = func_0x000181ce84e0(&uStackX_1c,uVar14,lVar18);
    } while (cVar7 == '\0');
    goto LAB_1807ffa37;
  }
  uVar11 = func_0x000180c361a0(*(undefined1 *)(*(longlong *)(object_address + 0x18) + 0x348));
  iStackX_18 = 0;
  uStackX_1c = uVar11;
  if (*(int *)(_DAT_183823e00 + 0x10) < 1) goto LAB_1807ffb40;
  do {
    lVar18 = FUN_181d1b2e0();
    if ((lVar18 != 0) && (lVar18 = FUN_180b33650(lVar18), lVar18 != 0)) {
      uVar14 = func_0x000181ce6390(lVar18);
      cVar7 = func_0x000181ce84e0(&uStackX_1c,uVar14,lVar18);
      if (cVar7 != '\0') break;
    }
LAB_1807ffb40:
    do {
      if (iStackX_18 == *(int *)(_DAT_183823e00 + 0x10)) goto LAB_1807ffb67;
      cVar7 = '\x01';
      if (iStackX_18 < *(int *)(_DAT_183823e00 + 0x10)) {
        cVar7 = -1;
      }
      if (-1 < cVar7) goto LAB_1807ffb67;
      iStackX_18 = iStackX_18 + 1;
    } while (*(int *)(_DAT_183823e00 + 0x10) <= iStackX_18);
  } while( true );
LAB_1807ffb67:
  iStackX_20 = *(int *)(_DAT_183823e00 + 0x10);
  bVar21 = SBORROW4(iStackX_20,*(int *)(_DAT_183823e00 + 0x10));
  iVar10 = iStackX_20 - *(int *)(_DAT_183823e00 + 0x10);
  uStackX_24 = uVar11;
  do {
    if (((bVar21 != iVar10 < 0) && (lVar18 = FUN_181d1b2e0(iStackX_20), lVar18 != 0)) &&
       (lVar18 = FUN_180b33650(lVar18), lVar18 != 0)) {
      uVar14 = func_0x000181ce6390(lVar18);
      cVar7 = func_0x000181ce84e0(&uStackX_24,uVar14,lVar18);
      if (cVar7 != '\0') break;
    }
    if (iStackX_20 == *(int *)(_DAT_183823e00 + 0x10)) break;
    cVar7 = '\x01';
    if (iStackX_20 < *(int *)(_DAT_183823e00 + 0x10)) {
      cVar7 = -1;
    }
    if (-1 < cVar7) break;
    iStackX_20 = iStackX_20 + 1;
    bVar21 = SBORROW4(iStackX_20,*(int *)(_DAT_183823e00 + 0x10));
    iVar10 = iStackX_20 - *(int *)(_DAT_183823e00 + 0x10);
  } while( true );
LAB_1807ffbf0:
  if (iStackX_18 != iStackX_20) {
    lVar18 = FUN_181d1b2e0();
    if (lVar18 == 0) {
      plVar17 = (longlong *)0x0;
    }
    else {
      plVar17 = (longlong *)FUN_180b33650(lVar18);
    }
    cVar7 = (**(code **)(*plVar17 + 0x530))();
    if (cVar7 != '\0') {
      iVar9 = iVar9 + 1;
    }
    do {
      do {
        if (iStackX_18 == *(int *)(_DAT_183823e00 + 0x10)) goto LAB_1807ffbf0;
        cVar7 = '\x01';
        if (iStackX_18 < *(int *)(_DAT_183823e00 + 0x10)) {
          cVar7 = -1;
        }
        if (-1 < cVar7) goto LAB_1807ffbf0;
        iStackX_18 = iStackX_18 + 1;
      } while (((*(int *)(_DAT_183823e00 + 0x10) <= iStackX_18) ||
               (lVar18 = FUN_181d1b2e0(), lVar18 == 0)) ||
              (lVar18 = FUN_180b33650(lVar18), lVar18 == 0));
      uVar14 = func_0x000181ce6390(lVar18);
      cVar7 = func_0x000181ce84e0(&uStackX_1c,uVar14,lVar18);
    } while (cVar7 == '\0');
    goto LAB_1807ffbf0;
  }
  if (iVar9 != 0) goto LAB_1807ffd06;
  if ((candidate_handle == 0xffffffff) || (_DAT_1839cbf50 == 0)) {
LAB_1807ffcf0:
    uVar14 = 0;
  }
  else {
    if ((candidate_handle == 0xfffffffe) ||
       ((lVar18 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((candidate_handle & 0x7fff) >> 9) * 8),
        lVar18 == 0 ||
        (puVar12 = (undefined8 *)((ulonglong)(candidate_handle & 0x1ff) * 0x70 + lVar18),
        puVar12 == (undefined8 *)0x0)))) {
      puVar12 = (undefined8 *)0x0;
    }
    else if (*(uint *)(puVar12 + 2) != candidate_handle) {
      puVar12 = (undefined8 *)0x0;
    }
    if (puVar12 == (undefined8 *)0x0) goto LAB_1807ffcf0;
    uVar14 = *puVar12;
  }
  cVar7 = FUN_180c4aca0(uVar14);
  if (cVar7 != '\0') {
    fVar23 = fVar23 + fVar22 * fVar24;
  }
LAB_1807ffd06:
  cVar7 = func_0x000180a27580(_DAT_184320808);
  if ((cVar7 != '\0') && (candidate_handle == _DAT_183c62f50)) {
    uVar14 = FUN_180a0e320(&iStackX_18,0);
    uVar15 = func_0x000180252080(&iStackX_20,0x183c62f54,fVar24);
    pcVar16 = (char *)func_0x0001802539c0(uVar14,afStackX_10,uVar15);
    if (*pcVar16 == -1) {
      fVar27 = _DAT_1829d7388;
    }
  }
  return fVar27 + fVar23;
}

