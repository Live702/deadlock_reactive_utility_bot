
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_18081a2b0(longlong param_1)

{
  char cVar1;
  int iVar2;
  int aiStackX_10 [6];
  
  if ((0 < *(int *)(_DAT_183c62538 + 0x58)) || (*(char *)(param_1 + 0x4ba0) != '\0')) {
    return 0;
  }
  iVar2 = *(int *)(_DAT_183c62708 + 0x58);
  if (((((((iVar2 < 0) ||
          (FUN_1824dc580(*(undefined8 *)(param_1 + 0x18),aiStackX_10), iVar2 == aiStackX_10[0])) ||
         (iVar2 = *(int *)(_DAT_183d29c40 + 0x58), iVar2 < 0)) ||
        (((FUN_1824dc580(*(undefined8 *)(param_1 + 0x18),aiStackX_10), iVar2 == aiStackX_10[0] ||
          (iVar2 = *(int *)(_DAT_183c625f8 + 0x58), iVar2 < 0)) ||
         ((FUN_1824dc580(*(undefined8 *)(param_1 + 0x18),aiStackX_10), iVar2 == aiStackX_10[0] ||
          ((*(int *)(param_1 + 0x4ac0) != -1 &&
           (*(int *)(param_1 + 0x4ac0) < *(int *)(param_1 + 0x4aa8))))))))) ||
       (*(char *)(_DAT_183c62578 + 0x58) != '\0')) ||
      (((*(int *)(_DAT_183c625c8 + 0x58) != 0 || (*(int *)(_DAT_183c625d8 + 0x58) != 0)) ||
       (*(char *)(_DAT_183c625e8 + 0x58) != '\0')))) ||
     (((*(char *)(_DAT_183c625a8 + 0x58) != '\0' || (*(char *)(_DAT_183c62588 + 0x58) != '\0')) ||
      ((*(char *)(_DAT_183c62598 + 0x58) != '\0' ||
       ((*(char *)(_DAT_183c625b8 + 0x58) != '\0' ||
        (cVar1 = func_0x0001803ab7a0(param_1 + 0x4940), cVar1 != '\0')))))))) {
    return 1;
  }
  cVar1 = func_0x0001807d7000(param_1 + 0x4940,0);
  if ((cVar1 != '\0') && (iVar2 = func_0x0001807eb830(param_1 + 0x4948), 0 < iVar2)) {
    return 1;
  }
  cVar1 = func_0x000180a27580(_DAT_184320808);
  if (((cVar1 == '\0') && (cVar1 = FUN_180a275c0(_DAT_184320808), cVar1 == '\0')) &&
     (cVar1 = func_0x000180a27560(_DAT_184320808), cVar1 == '\0')) {
    return 1;
  }
  return 0;
}

