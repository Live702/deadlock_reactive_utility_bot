
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong FUN_180830430(longlong *param_1)

{
  longlong *plVar1;
  uint *puVar2;
  longlong lVar3;
  float fVar4;
  undefined4 uVar5;
  float fVar6;
  undefined4 uVar7;
  char cVar8;
  uint uVar9;
  ulonglong uVar10;
  longlong *plVar11;
  undefined8 uVar12;
  longlong lVar13;
  uint *puVar14;
  longlong unaff_GS_OFFSET;
  bool bVar15;
  float fVar16;
  float fVar17;
  uint uVar18;
  float fVar19;
  float fVar20;
  float fVar21;
  float fVar22;
  float fVar23;
  float fVar24;
  float fVar25;
  float fVar26;
  int aiStackX_10 [2];
  float fStack_148;
  float fStack_144;
  float fStack_140;
  float fStack_138;
  float fStack_134;
  float fStack_130;
  undefined8 uStack_128;
  float fStack_120;
  undefined8 uStack_118;
  undefined4 uStack_110;
  undefined1 auStack_108 [8];
  undefined4 uStack_100;
  undefined1 auStack_f8 [16];
  int aiStack_e8 [2];
  uint *puStack_e0;
  undefined8 uStack_d8;
  
  FUN_1824dc580(param_1,aiStackX_10);
  aiStackX_10[0] = *(int *)(_DAT_183823e00 + 0x44) + aiStackX_10[0];
  uVar10 = (longlong)aiStackX_10[0] / (longlong)*(int *)(_DAT_183c62810 + 0x58) & 0xffffffff;
  if (aiStackX_10[0] % *(int *)(_DAT_183c62810 + 0x58) == 0) {
    FUN_180a0e320(aiStackX_10,*(undefined4 *)(param_1[2] + 0x38));
    fVar16 = (float)func_0x000180252070(aiStackX_10,param_1 + 0x310);
    uVar10 = param_1[100];
    if ((*(float *)(uVar10 + 0xcb4) <= fVar16) &&
       ((lVar13 = param_1[0x30d] + 0x10e0, lVar13 == 0 ||
        ((uVar10 = func_0x0001805576e0(lVar13), (char)uVar10 == '\0' &&
         (uVar10 = func_0x000180545bf0(lVar13), uVar10 == 0)))))) {
      plVar1 = param_1 + 0x30d;
      plVar11 = (longlong *)FUN_180c49100(*plVar1);
      uVar10 = 0;
      if (plVar11 != (longlong *)0x0) {
        puStack_e0 = (uint *)0x0;
        uStack_d8 = 0;
        aiStack_e8[0] = 0;
        fVar16 = (float)(**(code **)(*plVar11 + 0xbe8))(plVar11);
        lVar13 = param_1[0x30d];
        uVar12 = (**(code **)(*param_1 + 0x5c8))(param_1,auStack_108);
        FUN_180c45b60((char)param_1[0x69],uVar12,fVar16 * _DAT_1829d735c,lVar13,aiStack_e8,0x100,0xc
                      ,0,0,0x7fffffff);
        uVar9 = _DAT_1829d7490;
        uVar7 = _DAT_1829d739c;
        fVar6 = _DAT_1829d7398;
        uVar5 = _DAT_1829d7354;
        fVar16 = _DAT_1829d7330;
        puVar2 = puStack_e0 + (longlong)aiStack_e8[0] * 3;
        if (puStack_e0 != puVar2) {
          uVar10 = (ulonglong)__tls_index;
          puVar14 = puStack_e0;
          lVar13 = _DAT_1839cbf50;
          do {
            uVar18 = *puVar14;
            if ((uVar18 != 0xffffffff) && (lVar13 != 0)) {
              if ((uVar18 == 0xfffffffe) ||
                 ((lVar3 = *(longlong *)(lVar13 + (ulonglong)((uVar18 & 0x7fff) >> 9) * 8),
                  lVar3 == 0 ||
                  (plVar11 = (longlong *)((ulonglong)(uVar18 & 0x1ff) * 0x70 + lVar3),
                  plVar11 == (longlong *)0x0)))) {
                plVar11 = (longlong *)0x0;
              }
              else if (*(uint *)(plVar11 + 2) != uVar18) {
                plVar11 = (longlong *)0x0;
              }
              if ((plVar11 != (longlong *)0x0) &&
                 (plVar11 = (longlong *)*plVar11, plVar11 != (longlong *)0x0)) {
                cVar8 = (**(code **)(*plVar11 + 0x538))(plVar11);
                if ((cVar8 != '\0') &&
                   ((cVar8 = (**(code **)(*plVar11 + 0xcd8))(plVar11), cVar8 == '\0' &&
                    (lVar13 = FUN_180c49100(plVar11), lVar13 != 0)))) {
                  fVar17 = (float)FUN_18026be60(lVar13);
                  if ((fVar6 <= fVar17) || (*(int *)(lVar13 + 0x1640) - 2U < 2)) {
                    lVar13 = *(longlong *)(param_1[0x30e] + 0x4b98);
                    fVar17 = (float)*(int *)(param_1[0x30e] + 0x4a34) * *(float *)(lVar13 + 0x80) +
                             *(float *)(lVar13 + 0x78);
                    (**(code **)(*plVar11 + 0x5c8))(plVar11,&fStack_138);
                    (**(code **)(**(longlong **)(param_1[0x30e] + 0x18) + 0x5c8))
                              (*(longlong **)(param_1[0x30e] + 0x18),&fStack_148);
                    FUN_180266d00(plVar11,&uStack_118);
                    FUN_180266d00(*plVar1,auStack_108);
                    fVar25 = fStack_134 - fStack_144;
                    fVar26 = fStack_138 - fStack_148;
                    uStack_110 = 0;
                    fStack_130 = 0.0;
                    fStack_140 = 0.0;
                    uStack_100 = 0;
                    uVar12 = (**(code **)(*param_1 + 0x5c8))(param_1,auStack_f8);
                    cVar8 = FUN_180c39e20(uVar12,plVar11,0);
                    if (cVar8 == '\0') {
LAB_18083086b:
                      fVar17 = fVar17 - *(float *)(*(longlong *)(param_1[0x30e] + 0x4b98) + 0x7c);
                      if (fVar16 <= fVar17) {
                        fVar17 = fVar16;
                      }
                    }
                    else {
                      lVar13 = FUN_180e1bd40(*plVar1);
                      fVar20 = *(float *)(lVar13 + 0x10);
                      fVar23 = *(float *)(lVar13 + 0x14);
                      fVar24 = *(float *)(lVar13 + 0x18);
                      fVar4 = *(float *)(lVar13 + 0x1c);
                      fVar19 = fVar23 * fRam00000001844be448 - fRam00000001844be444 * fVar24;
                      fVar21 = fVar24 * _DAT_1844be440 - fRam00000001844be448 * fVar20;
                      fVar22 = fVar20 * fRam00000001844be444 - _DAT_1844be440 * fVar23;
                      fVar19 = fVar19 + fVar19;
                      fVar21 = fVar21 + fVar21;
                      fVar22 = fVar22 + fVar22;
                      if (((fVar22 * fVar23 - fVar21 * fVar24) + fVar4 * fVar19 + _DAT_1844be440) *
                          fVar26 + fVar25 * ((fVar19 * fVar24 - fVar22 * fVar20) +
                                            fVar4 * fVar21 + fRam00000001844be444) +
                                   ((fVar21 * fVar20 - fVar19 * fVar23) +
                                   fVar4 * fVar22 + fRam00000001844be448) * 0.0 < 0.0)
                      goto LAB_18083086b;
                    }
                    if ((*(int *)(*(longlong *)(*(longlong *)(unaff_GS_OFFSET + 0x58) + uVar10 * 8)
                                 + 0x4b48) < _DAT_183c674f8) &&
                       (FUN_1828cd2bc(&DAT_183c674f8), _DAT_183c674f8 == -1)) {
                      uVar18 = V_cosf(uVar7);
                      _DAT_183c674f4 = (float)(uVar18 & uVar9);
                      FUN_1828cd250(&DAT_183c674f8);
                    }
                    fVar25 = _DAT_183c674f4;
                    uStack_128 = uStack_118;
                    fStack_120 = 0.0;
                    FUN_180249790(&uStack_128);
                    fVar26 = fStack_144 - fStack_134;
                    fVar24 = fStack_140 - fStack_130;
                    fVar23 = fStack_148 - fStack_138;
                    fVar20 = fVar24 * fStack_120 + fVar26 * uStack_128._4_4_ +
                             fVar23 * (float)uStack_128;
                    if (0.0 < fVar25) {
                      if (0.0 <= fVar20) {
                        bVar15 = fVar20 * fVar20 <
                                 (fVar26 * fVar26 + fVar23 * fVar23 + fVar24 * fVar24) * fVar25 *
                                 fVar25;
                        goto LAB_180830969;
                      }
                    }
                    else {
                      if (fVar20 <= 0.0) {
                        bVar15 = (fVar26 * fVar26 + fVar23 * fVar23 + fVar24 * fVar24) * fVar25 *
                                 fVar25 < fVar20 * fVar20;
LAB_180830969:
                        if (bVar15) goto LAB_18083098a;
                      }
                      fVar25 = (float)RandomFloat(0,uVar5);
                      if (fVar25 <= fVar17) {
                        param_1[0x2e7] = param_1[0x2e7] | 0x40000000000;
                        uVar10 = 1;
                        goto LAB_1808309a4;
                      }
                    }
                  }
                }
LAB_18083098a:
                lVar13 = _DAT_1839cbf50;
              }
            }
            puVar14 = puVar14 + 3;
          } while (puVar14 != puVar2);
        }
        uVar10 = 0;
LAB_1808309a4:
        aiStack_e8[0] = 0;
        if ((uStack_d8 & 0xc000000000000000) == 0) {
          uVar9 = uStack_d8._4_4_;
          if (puStack_e0 != (uint *)0x0) {
            (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))
                      (*(longlong **)g_pMemAlloc_exref,puStack_e0);
            puStack_e0 = (uint *)0x0;
            uVar9 = uStack_d8._4_4_;
          }
          uStack_d8 = uStack_d8 & 0xffffffff00000000;
          if (((uVar9 & 0xc0000000) == 0) && (puStack_e0 != (uint *)0x0)) {
            (**(code **)(**(longlong **)g_pMemAlloc_exref + 0x18))
                      (*(longlong **)g_pMemAlloc_exref,puStack_e0);
          }
        }
        return uVar10;
      }
    }
  }
  return uVar10 & 0xffffffffffffff00;
}

