
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

bool FUN_1805e1970(longlong *param_1,char param_2)

{
  byte bVar1;
  bool bVar2;
  ushort uVar3;
  char cVar4;
  ushort uVar5;
  int iVar6;
  undefined8 *puVar7;
  longlong lVar8;
  longlong *plVar9;
  undefined8 uVar10;
  ulonglong uVar11;
  undefined *puVar12;
  uint uVar13;
  undefined *puVar14;
  int iVar15;
  uint *puVar16;
  char cStackX_8;
  undefined7 uStackX_9;
  uint uStackX_18;
  byte bStackX_20;
  longlong *plStack_b8;
  uint uStack_98;
  uint uStack_94;
  uint auStack_90 [8];
  ushort uStack_70;
  undefined4 uStack_68;
  undefined4 uStack_64;
  undefined4 uStack_60;
  undefined4 uStack_5c;
  undefined *puStack_58;
  longlong lStack_48;
  longlong *plStack_40;
  
  FUN_180622350(param_1,&UNK_182b04a88);
  if (param_1[0x1a8] == 0) {
    plStack_b8 = (longlong *)0x0;
LAB_1805e1a5b:
    uStackX_18 = *(uint *)(param_1 + 0x1e2) & 0x18000;
    bStackX_20 = (byte)(*(uint *)(param_1 + 0x1e2) >> 0x10) & 1;
LAB_1805e1a78:
    bVar2 = false;
  }
  else {
    uVar13 = *(uint *)(param_1[0x1a8] + 0x48);
    if ((uVar13 == 0xffffffff) || (_DAT_1839cbf50 == 0)) {
LAB_1805e1a05:
      plStack_b8 = (longlong *)0x0;
    }
    else {
      if ((uVar13 == 0xfffffffe) ||
         ((lVar8 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar13 & 0x7fff) >> 9) * 8),
          lVar8 == 0 ||
          (puVar7 = (undefined8 *)((ulonglong)(uVar13 & 0x1ff) * 0x70 + lVar8),
          puVar7 == (undefined8 *)0x0)))) {
        puVar7 = (undefined8 *)0x0;
      }
      else if (*(uint *)(puVar7 + 2) != uVar13) {
        puVar7 = (undefined8 *)0x0;
      }
      if (puVar7 == (undefined8 *)0x0) goto LAB_1805e1a05;
      plStack_b8 = (longlong *)*puVar7;
    }
    if (plStack_b8 == (longlong *)0x0) goto LAB_1805e1a5b;
    lVar8 = func_0x000180e27e70(plStack_b8);
    uStackX_18 = *(uint *)(param_1 + 0x1e2) & 0x18000;
    bStackX_20 = (byte)(*(uint *)(param_1 + 0x1e2) >> 0x10) & 1;
    if ((lVar8 == 0) || (*(int *)(lVar8 + 0xc40) != 6)) goto LAB_1805e1a78;
    bVar2 = true;
  }
  if ((uStackX_18 == 0) || ((plStack_b8 != (longlong *)0x0 && (!bVar2)))) {
    cStackX_8 = '\0';
  }
  else {
    cStackX_8 = '\x01';
  }
  if (*(char *)((longlong)param_1 + 0xf69) != '\0') {
    if (plStack_b8 == (longlong *)0x0) {
      puStack_58 = &UNK_182b04aa0;
      uStack_68 = 0x82b042d0;
      uStack_64 = 1;
      uStack_60 = 0x14d0;
      uStack_5c = 0;
      (**(code **)(*param_1 + 0xd50))(param_1,_DAT_183bcac90,&uStack_68);
    }
    *(undefined1 *)((longlong)param_1 + 0xf69) = 0;
  }
  puVar16 = &uStack_98;
  uStack_98 = _DAT_183bcac84;
  uStack_94 = _DAT_183bcac74;
  auStack_90[0] = 0;
  auStack_90[1] = 0;
  auStack_90[2] = 0;
  auStack_90[3] = 0;
  uStack_70 = 0;
  auStack_90[4] = 0;
  auStack_90[5] = 0;
  auStack_90[6] = 0;
  auStack_90[7] = 0;
  do {
    uVar13 = *puVar16;
    if ((uVar13 != 0xffffffff) && (uVar13 != _DAT_183bcac58)) {
      auStack_90[(uVar13 & 0xffff) >> 5] =
           auStack_90[(uVar13 & 0xffff) >> 5] | 1 << ((byte)uVar13 & 0x1f);
    }
    puVar16 = puVar16 + 1;
  } while (puVar16 != auStack_90);
  bVar2 = true;
  if (((*(char *)((longlong)param_1 + 0xe62) == '\0') && (param_1[0x1cd] != 0)) &&
     (cVar4 = func_0x0001806efd10(param_1 + 0x1c1), cVar4 == '\0')) {
    cVar4 = FUN_1805f4870(param_1[0x1cd],_DAT_183bcac84);
    if (((cVar4 == '\0') && (cVar4 = FUN_1805f8110(param_1,_DAT_183bcac84), cVar4 == '\0')) &&
       ((_DAT_183bcac84 != 0xffffffff && (_DAT_183bcac84 != _DAT_183bcac58)))) {
      auStack_90[(_DAT_183bcac84 & 0xffff) >> 5] =
           auStack_90[(_DAT_183bcac84 & 0xffff) >> 5] & ~(1 << ((byte)_DAT_183bcac84 & 0x1f));
    }
    cVar4 = FUN_1805f4870(param_1[0x1cd],_DAT_183bcac74);
    if (((cVar4 == '\0') && (cVar4 = FUN_1805f8110(param_1,_DAT_183bcac74), cVar4 == '\0')) &&
       ((_DAT_183bcac74 != 0xffffffff && (_DAT_183bcac74 != _DAT_183bcac58)))) {
      auStack_90[(_DAT_183bcac74 & 0xffff) >> 5] =
           auStack_90[(_DAT_183bcac74 & 0xffff) >> 5] & ~(1 << ((byte)_DAT_183bcac74 & 0x1f));
    }
    if (((*(uint *)(param_1[0x1cd] + 0x14) & 0x200) == 0) && (bVar2 = true, param_2 == '\0')) {
      bVar2 = false;
    }
  }
  (**(code **)(*param_1 + 0xd48))(param_1,auStack_90);
  uVar13 = _DAT_183bcac84;
  uVar3 = (ushort)(_DAT_183bcac84 >> 0x10);
  plVar9 = plStack_b8;
  if (cStackX_8 == '\0') {
    if ((((_DAT_183bcac84 != 0xffffffff) && (_DAT_183bcac84 != _DAT_183bcac58)) &&
        (lVar8 = FUN_1805e3060(), uStack_70 != 0xffff)) && (uVar3 != 0xffff)) {
      if ((uStack_70 == uVar3) || (uStack_70 == 0)) {
LAB_1805e1cc7:
        if ((auStack_90[(uVar13 & 0xffff) >> 5] >> (uVar13 & 0x1f) & 1) != 0) goto LAB_1805e1e9d;
      }
      else {
        uVar5 = uStack_70;
        do {
          uVar5 = *(ushort *)(*(longlong *)(*(longlong *)(lVar8 + 8) + (ulonglong)uVar5 * 8) + 4);
          if (uVar5 == uVar3) goto LAB_1805e1cc7;
        } while (uVar5 != 0);
      }
    }
    if ((_DAT_183bcac74 != 0xffffffff) && (_DAT_183bcac74 != _DAT_183bcac58)) {
      uVar3 = (ushort)(_DAT_183bcac74 >> 0x10);
      lVar8 = FUN_1805e3060();
      if ((uStack_70 != 0xffff) && (((uVar3 != 0xffff && (uStack_70 != uVar3)) && (uStack_70 != 0)))
         ) {
        uVar5 = uStack_70;
        do {
          uVar5 = *(ushort *)(*(longlong *)(*(longlong *)(lVar8 + 8) + (ulonglong)uVar5 * 8) + 4);
          if (uVar5 == uVar3) break;
        } while (uVar5 != 0);
      }
    }
    if (!bVar2) {
      *(undefined1 *)(param_1 + 0x1a9) = 1;
      FUN_180622350(param_1,&UNK_182b04ab0);
      FUN_180622350(param_1,&UNK_182b01978);
      goto LAB_1805e223b;
    }
  }
  else {
    if (((_DAT_183bcac84 != 0xffffffff) && (_DAT_183bcac84 != _DAT_183bcac58)) &&
       ((lVar8 = FUN_1805e3060(), uStack_70 != 0xffff && (uVar3 != 0xffff)))) {
      if ((uStack_70 == uVar3) || (uStack_70 == 0)) {
LAB_1805e1dd7:
        if ((auStack_90[(uVar13 & 0xffff) >> 5] >> (uVar13 & 0x1f) & 1) != 0) goto LAB_1805e1e9d;
      }
      else {
        uVar5 = uStack_70;
        do {
          uVar5 = *(ushort *)(*(longlong *)(*(longlong *)(lVar8 + 8) + (ulonglong)uVar5 * 8) + 4);
          if (uVar5 == uVar3) goto LAB_1805e1dd7;
        } while (uVar5 != 0);
      }
    }
    uVar13 = _DAT_183bcac74;
    if ((_DAT_183bcac74 != 0xffffffff) && (_DAT_183bcac74 != _DAT_183bcac58)) {
      uVar3 = (ushort)(_DAT_183bcac74 >> 0x10);
      lVar8 = FUN_1805e3060();
      if ((uStack_70 != 0xffff) && (uVar3 != 0xffff)) {
        if ((uStack_70 == uVar3) || (uStack_70 == 0)) {
LAB_1805e1e57:
          if ((auStack_90[(uVar13 & 0xffff) >> 5] >> (uVar13 & 0x1f) & 1) != 0) goto LAB_1805e1e9d;
        }
        else {
          uVar5 = uStack_70;
          do {
            uVar5 = *(ushort *)(*(longlong *)(*(longlong *)(lVar8 + 8) + (ulonglong)uVar5 * 8) + 4);
            if (uVar5 == uVar3) goto LAB_1805e1e57;
          } while (uVar5 != 0);
        }
      }
    }
    if ((undefined8 *)param_1[0x1cd] != (undefined8 *)0x0) {
      puVar14 = *(undefined **)param_1[0x1cd];
      puVar12 = &UNK_1829c0fa6;
      if (puVar14 != (undefined *)0x0) {
        puVar12 = puVar14;
      }
      DevMsg(2,&UNK_182b04af0,puVar12);
    }
  }
LAB_1805e1e9d:
  *(undefined1 *)(param_1 + 0x1a9) = 0;
  if (((int)param_1[0x188] != 0) &&
     (cVar4 = (**(code **)(*param_1 + 0xdb8))(param_1), cVar4 != '\0')) {
    plVar9 = (longlong *)(**(code **)(*param_1 + 0xdc0))(param_1);
    (**(code **)(*(longlong *)param_1[0x1a8] + 0xf0))();
    if (plVar9 != plStack_b8) {
      iVar15 = (int)param_1[0x1ea];
      while( true ) {
        plStack_40 = plVar9;
        if (iVar15 == -1) break;
        lVar8 = 0;
        if ((*(uint *)((longlong)param_1 + 0xf44) & 0x7fffffff) != 0) {
          lVar8 = param_1[0x1e9];
        }
        iVar6 = *(int *)((longlong)iVar15 * 0x38 + lVar8);
        if (iVar6 == -1) goto LAB_1805e1f32;
        iVar15 = iVar6;
      }
      goto LAB_1805e1ff1;
    }
  }
  if (plStack_b8 == (longlong *)0x0) {
    if (plVar9 != (longlong *)0x0) goto LAB_1805e1ff1;
  }
  else {
    cVar4 = (**(code **)(*plStack_b8 + 0x530))(plStack_b8);
    if (cVar4 == '\0') {
      puStack_58 = &UNK_182b04aa0;
      uStack_68 = 0x82b042d0;
      uStack_64 = 1;
      uStack_60 = 0x153a;
      uStack_5c = 0;
      (**(code **)(*param_1 + 0xd50))(param_1,_DAT_183bcac90,&uStack_68);
    }
  }
  if (cStackX_8 == '\0') goto LAB_1805e223b;
  goto LAB_1805e1ff1;
LAB_1805e1f32:
  do {
    iVar6 = FUN_180607400(param_1 + 0x1e8,iVar15);
    lVar8 = 0;
    if ((*(uint *)((longlong)param_1 + 0xf44) & 0x7fffffff) != 0) {
      lVar8 = param_1[0x1e9];
    }
    lVar8 = *(longlong *)((longlong)iVar15 * 0x38 + 0x10 + lVar8);
    uVar10 = FUN_180680c80();
    if (lVar8 == 0) {
      plVar9 = (longlong *)(param_1[0x1da] + 0x48);
      if (param_1[0x1da] == 0) {
        plVar9 = (longlong *)0x0;
      }
      plVar9 = (longlong *)(**(code **)(*plVar9 + 0x20))(plVar9,1);
      (**(code **)(*plVar9 + 0x28))(plVar9,&cStackX_8);
      lVar8 = CONCAT71(uStackX_9,cStackX_8);
    }
    lStack_48 = lVar8;
    uVar11 = FUN_180680570(uVar10,&lStack_48);
    if (((uVar11 & 2) != 0) && (iVar15 != -1)) {
      FUN_180616660(param_1 + 0x1e8,iVar15);
      FUN_1805eeb30(param_1 + 0x1e8,iVar15);
      *(int *)((longlong)param_1 + 0xf54) = *(int *)((longlong)param_1 + 0xf54) + -1;
    }
    plVar9 = plStack_40;
    iVar15 = iVar6;
  } while (iVar6 != -1);
LAB_1805e1ff1:
  puVar14 = &UNK_182b04b34;
  if (plVar9 == (longlong *)0x0) {
    puVar12 = &UNK_182b04b34;
  }
  else {
    puVar12 = (undefined *)func_0x0001824bdcb0(plVar9[2]);
  }
  if (plStack_b8 != (longlong *)0x0) {
    puVar14 = (undefined *)func_0x0001824bdcb0(plStack_b8[2]);
  }
  FUN_180622350(param_1,&UNK_182b04b40,puVar14,puVar12);
  *(uint *)(param_1 + 0x1e2) = *(uint *)(param_1 + 0x1e2) & 0xfffe7fff;
  FUN_1806127e0(param_1,plVar9);
  uVar13 = _DAT_183bcac7c;
  if ((uStackX_18 != 0) && (_DAT_183bcac7c != 0xffffffff)) {
    bVar1 = (byte)_DAT_183bcac7c;
    if (*(char *)((longlong)param_1 + 0xd34) == '\0') {
      if ((_DAT_183bcac7c != _DAT_183bcac58) &&
         (puVar16 = (uint *)((longlong)param_1 +
                            (ulonglong)((_DAT_183bcac7c & 0xffff) >> 5) * 4 + 0xc58),
         *puVar16 = *puVar16 & ~(1 << (bVar1 & 0x1f)), uVar13 != _DAT_183bcac58)) {
        puVar16 = (uint *)((longlong)param_1 + (ulonglong)((uVar13 & 0xffff) >> 5) * 4 + 0xca0);
        *puVar16 = *puVar16 & ~(1 << (bVar1 & 0x1f));
      }
    }
    else if ((_DAT_183bcac7c != _DAT_183bcac58) &&
            (puVar16 = (uint *)((longlong)param_1 +
                               (ulonglong)((_DAT_183bcac7c & 0xffff) >> 5) * 4 + 0xce8),
            *puVar16 = *puVar16 & ~(1 << (bVar1 & 0x1f)), uVar13 != _DAT_183bcac58)) {
      puVar16 = (uint *)((longlong)param_1 + (ulonglong)((uVar13 & 0xffff) >> 5) * 4 + 0xd0c);
      *puVar16 = *puVar16 | 1 << (bVar1 & 0x1f);
    }
  }
  if (plVar9 == (longlong *)0x0) {
    cVar4 = FUN_1805f4480(param_1,_DAT_183bcac90);
    if (cVar4 == '\0') {
      puStack_58 = &UNK_182b04aa0;
      uStack_68 = 0x82b042d0;
      uStack_64 = 1;
      uStack_60 = 0x1550;
      uStack_5c = 0;
      (**(code **)(*param_1 + 0xd50))(param_1,_DAT_183bcac78,&uStack_68);
    }
    if (bStackX_20 != 0) {
      FUN_1805ed760(param_1 + 0x20c,plStack_b8,param_1);
    }
    FUN_1805ed760(param_1 + 0x209,plStack_b8,param_1);
  }
  else {
    cVar4 = (**(code **)(*plVar9 + 0x538))(plVar9);
    uVar13 = 0x8000;
    if (cVar4 != '\0') {
      uVar13 = 0x10000;
    }
    *(uint *)(param_1 + 0x1e2) = *(uint *)(param_1 + 0x1e2) | uVar13;
  }
LAB_1805e223b:
  return plVar9 != (longlong *)0x0;
}

