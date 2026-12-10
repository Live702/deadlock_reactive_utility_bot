
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4 FUN_180d3d0b0(longlong *param_1)

{
  longlong *plVar1;
  uint *puVar2;
  longlong lVar3;
  byte bVar4;
  char cVar5;
  undefined4 uVar6;
  uint uVar7;
  longlong *plVar8;
  undefined8 uVar9;
  char *pcVar10;
  longlong *plVar11;
  int iVar12;
  ulonglong uVar13;
  undefined8 *puVar14;
  uint uVar15;
  int iVar16;
  longlong *plVar17;
  longlong lVar18;
  uint *puVar19;
  longlong lVar20;
  longlong lVar21;
  longlong lVar22;
  longlong unaff_GS_OFFSET;
  float fVar23;
  float fVar24;
  float fVar25;
  float afStackX_10 [2];
  float afStackX_18 [2];
  undefined1 auStackX_20 [8];
  undefined8 in_stack_ffffffffffffff08;
  undefined1 auStack_c8 [16];
  int aiStack_b8 [2];
  uint *puStack_b0;
  undefined8 uStack_a8;
  int aiStack_98 [4];
  float fStack_88;
  
  uVar6 = (undefined4)((ulonglong)in_stack_ffffffffffffff08 >> 0x20);
  plVar8 = (longlong *)func_0x0001806ed8c0();
  if ((plVar8 == (longlong *)0x0) || (1 < (byte)(*(char *)((longlong)plVar8 + 0x2f1) - 1U))) {
    return 0;
  }
  uVar9 = func_0x000180252080(auStackX_20,param_1 + 0x23,_DAT_1829d7320);
  FUN_180a0e320(afStackX_18,*(undefined4 *)(*(longlong *)(param_1[7] + 0x10) + 0x38));
  pcVar10 = (char *)func_0x0001802539c0(uVar9,afStackX_10,afStackX_18);
  if (*pcVar10 < '\x01') {
    FUN_180a0e320(afStackX_10,*(undefined4 *)(*(longlong *)(param_1[7] + 0x10) + 0x38));
    lVar21 = *(longlong *)(unaff_GS_OFFSET + 0x58);
    uVar13 = (ulonglong)__tls_index;
    *(float *)(param_1 + 0x23) = afStackX_10[0];
    lVar20 = plVar8[100];
    lVar21 = *(longlong *)(lVar21 + uVar13 * 8);
    lVar22 = plVar8[0x7c];
    if ((*(int *)(lVar21 + 0x4b48) < _DAT_1839de048) &&
       (FUN_1828cd2bc(&DAT_1839de048), _DAT_1839de048 == -1)) {
      _DAT_1839de044 = 1.0;
      FUN_1828cd250(&DAT_1839de048);
    }
    if ((*(int *)(lVar21 + 0x4b48) < _DAT_1839de080) &&
       (FUN_1828cd2bc(&DAT_1839de080), _DAT_1839de080 == -1)) {
      _DAT_1839de068 = _DAT_1829c8cb0;
      _DAT_1839de050 = 0xffffffffffffffff;
      _DAT_1839de058 = 0xffffffff;
      _DAT_1839de05c = 0;
      _DAT_1839de064 = 0;
      _DAT_1839de070 = _DAT_1829c8cb8;
      _DAT_1839de078 = 0;
      FUN_1828cd250(&DAT_1839de080);
    }
    FUN_18190e110(lVar22,aiStack_98,0x54,&DAT_1839de050,CONCAT44(uVar6,_DAT_1829d73c4));
    if (aiStack_98[0] == 0) {
      fStack_88 = _DAT_1839de044;
    }
    fVar25 = fStack_88 * *(float *)(lVar20 + 0x328);
    fVar24 = fStack_88 * *(float *)(lVar20 + 0x324);
    afStackX_10[0] = fVar24;
    afStackX_18[0] = fVar25;
    fVar23 = (float)func_0x000180246860(afStackX_18,afStackX_10);
    plVar1 = param_1 + 0x20;
    if (fVar23 == 0.0) {
      *(undefined4 *)plVar1 = 0;
      uVar6 = 0;
    }
    else {
      puStack_b0 = (uint *)0x0;
      uStack_a8 = 0;
      aiStack_b8[0] = 0;
      bVar4 = func_0x000180e202f0(plVar8,0x21);
      lVar21 = param_1[0x2a];
      uVar9 = (**(code **)(*param_1 + 0xf0))(param_1,auStack_c8);
      FUN_180c45b60((char)plVar8[0x69],uVar9,fVar23,plVar8,aiStack_b8,(int)lVar21,
                    (bVar4 ^ 1) * 0x40 + 4,0,0,0x7fffffff);
      func_0x000180c50390(aiStack_b8);
      *(undefined4 *)plVar1 = 0;
      puVar2 = puStack_b0 + (longlong)aiStack_b8[0] * 3;
      uVar13 = uStack_a8;
      for (puVar19 = puStack_b0; uStack_a8 = uVar13, puVar19 != puVar2; puVar19 = puVar19 + 3) {
        uVar7 = *puVar19;
        if ((uVar7 == 0xffffffff) || (_DAT_1839cbf50 == 0)) {
LAB_180d3d495:
          plVar17 = (longlong *)0x0;
        }
        else {
          if ((uVar7 == 0xfffffffe) ||
             ((lVar21 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar7 & 0x7fff) >> 9) * 8),
              lVar21 == 0 ||
              (puVar14 = (undefined8 *)((ulonglong)(uVar7 & 0x1ff) * 0x70 + lVar21),
              puVar14 == (undefined8 *)0x0)))) {
            puVar14 = (undefined8 *)0x0;
          }
          else if (*(uint *)(puVar14 + 2) != uVar7) {
            puVar14 = (undefined8 *)0x0;
          }
          if (puVar14 == (undefined8 *)0x0) goto LAB_180d3d495;
          plVar17 = (longlong *)*puVar14;
        }
        cVar5 = (**(code **)(*plVar17 + 0x538))(plVar17);
        if (cVar5 == '\0') {
          fVar23 = fVar25;
        }
        else {
          fVar23 = fVar24;
        }
        if ((float)puVar19[1] <= fVar23) {
          cVar5 = (**(code **)(*plVar17 + 0x560))(plVar17);
          if (cVar5 != '\0') {
            plVar11 = (longlong *)(**(code **)(*plVar17 + 0x570))(plVar17);
            cVar5 = (**(code **)(*plVar11 + 0x9f8))(plVar11,plVar8);
            if (cVar5 == '\0') goto LAB_180d3d550;
          }
          cVar5 = (**(code **)(*plVar8 + 0x1048))(plVar8,plVar17);
          if (cVar5 != '\0') {
            lVar21 = plVar17[2];
            if (lVar21 == 0) {
              afStackX_10[0] = -NAN;
            }
            else {
              uVar7 = *(uint *)(lVar21 + 0x10);
              uVar15 = 0x7fff;
              if (uVar7 != 0xffffffff) {
                uVar15 = uVar7 & 0x7fff;
              }
              afStackX_10[0] =
                   (float)(((uVar7 >> 0xf) - (*(uint *)(lVar21 + 0x30) & 1)) * 0x8000 | uVar15);
            }
            FUN_1802542c0(plVar1,afStackX_10);
          }
        }
LAB_180d3d550:
        uVar13 = uStack_a8;
      }
      uStack_a8._4_4_ = (uint)(uVar13 >> 0x20);
      uVar6 = (undefined4)param_1[0x20];
      aiStack_b8[0] = 0;
      if ((uVar13 & 0xc000000000000000) == 0) {
        uVar7 = uStack_a8._4_4_;
        if (puStack_b0 != (uint *)0x0) {
          (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))
                    (*(longlong **)g_pMemAlloc_exref,puStack_b0);
          puStack_b0 = (uint *)0x0;
          uVar7 = uStack_a8._4_4_;
        }
        uStack_a8 = uStack_a8 & 0xffffffff00000000;
        if (((uVar7 & 0xc0000000) == 0) && (puStack_b0 != (uint *)0x0)) {
          (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))
                    (*(longlong **)g_pMemAlloc_exref,puStack_b0);
        }
      }
    }
  }
  else {
    iVar16 = (int)param_1[0x20] + -1;
    if (-1 < iVar16) {
      lVar18 = (longlong)(int)param_1[0x20] << 2;
      lVar21 = (longlong)iVar16 * 4;
      lVar20 = _DAT_1839cbf50;
      lVar22 = lVar21;
      do {
        uVar7 = *(uint *)(lVar22 + param_1[0x21]);
        if ((uVar7 == 0xffffffff) || (lVar20 == 0)) {
LAB_180d3d1d7:
          iVar12 = ((int)param_1[0x20] - iVar16) + -1;
          if (0 < iVar12) {
            FUN_18291b100(lVar21 + param_1[0x21],lVar18 + param_1[0x21],(longlong)iVar12 << 2);
          }
          *(int *)(param_1 + 0x20) = (int)param_1[0x20] + -1;
          lVar20 = _DAT_1839cbf50;
        }
        else {
          if ((uVar7 == 0xfffffffe) ||
             ((lVar3 = *(longlong *)(lVar20 + (ulonglong)((uVar7 & 0x7fff) >> 9) * 8), lVar3 == 0 ||
              (plVar8 = (longlong *)((ulonglong)(uVar7 & 0x1ff) * 0x70 + lVar3),
              plVar8 == (longlong *)0x0)))) {
            plVar8 = (longlong *)0x0;
          }
          else if (*(uint *)(plVar8 + 2) != uVar7) {
            plVar8 = (longlong *)0x0;
          }
          if ((plVar8 == (longlong *)0x0) || (*plVar8 == 0)) goto LAB_180d3d1d7;
        }
        lVar18 = lVar18 + -4;
        lVar21 = lVar21 + -4;
        lVar22 = lVar22 + -4;
        iVar16 = iVar16 + -1;
      } while (-1 < iVar16);
    }
    uVar6 = (undefined4)param_1[0x20];
  }
  return uVar6;
}

