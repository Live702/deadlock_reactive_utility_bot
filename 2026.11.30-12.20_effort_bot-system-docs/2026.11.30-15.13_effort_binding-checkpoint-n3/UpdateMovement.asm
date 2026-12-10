
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180854810 <.text+0x853810>:
   180854810:	40 55                	rex push rbp
   180854812:	41 56                	push   r14
   180854814:	48 8d 6c 24 e8       	lea    rbp,[rsp-0x18]
   180854819:	48 81 ec 18 01 00 00 	sub    rsp,0x118
   180854820:	48 8b 05 f9 5a 44 03 	mov    rax,QWORD PTR [rip+0x3445af9]        # 0x183c9a320
   180854827:	4c 8b f1             	mov    r14,rcx
   18085482a:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   18085482e:	0f 85 82 06 00 00    	jne    0x180854eb6
   180854834:	e8 57 4c 5e 00       	call   0x180e39490
   180854839:	f3 0f 10 00          	movss  xmm0,DWORD PTR [rax]
   18085483d:	41 0f 2e 86 84 17 00 	ucomiss xmm0,DWORD PTR [r14+0x1784]
   180854844:	00 
   180854845:	7a 24                	jp     0x18085486b
   180854847:	75 22                	jne    0x18085486b
   180854849:	f3 0f 10 40 04       	movss  xmm0,DWORD PTR [rax+0x4]
   18085484e:	41 0f 2e 86 88 17 00 	ucomiss xmm0,DWORD PTR [r14+0x1788]
   180854855:	00 
   180854856:	7a 13                	jp     0x18085486b
   180854858:	75 11                	jne    0x18085486b
   18085485a:	f3 0f 10 40 08       	movss  xmm0,DWORD PTR [rax+0x8]
   18085485f:	41 0f 2e 86 8c 17 00 	ucomiss xmm0,DWORD PTR [r14+0x178c]
   180854866:	00 
   180854867:	7a 02                	jp     0x18085486b
   180854869:	74 27                	je     0x180854892
   18085486b:	49 8b ce             	mov    rcx,r14
   18085486e:	e8 1d 4c 5e 00       	call   0x180e39490
   180854873:	f2 0f 10 00          	movsd  xmm0,QWORD PTR [rax]
   180854877:	f2 41 0f 11 86 84 17 	movsd  QWORD PTR [r14+0x1784],xmm0
   18085487e:	00 00 
   180854880:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
   180854883:	41 89 86 8c 17 00 00 	mov    DWORD PTR [r14+0x178c],eax
   18085488a:	41 c6 86 50 0d 00 00 	mov    BYTE PTR [r14+0xd50],0x1
   180854891:	01 
   180854892:	48 b8 00 00 00 00 00 	movabs rax,0x100000000000
   180854899:	10 00 00 
   18085489c:	49 85 86 30 17 00 00 	test   QWORD PTR [r14+0x1730],rax
   1808548a3:	0f 85 0d 06 00 00    	jne    0x180854eb6
   1808548a9:	49 8b 8e 68 18 00 00 	mov    rcx,QWORD PTR [r14+0x1868]
   1808548b0:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1808548b3:	ff 90 30 05 00 00    	call   QWORD PTR [rax+0x530]
   1808548b9:	84 c0                	test   al,al
   1808548bb:	0f 84 f5 05 00 00    	je     0x180854eb6
   1808548c1:	49 8b ce             	mov    rcx,r14
   1808548c4:	e8 07 c9 fe ff       	call   0x1808411d0
   1808548c9:	84 c0                	test   al,al
   1808548cb:	0f 84 e5 05 00 00    	je     0x180854eb6
   1808548d1:	0f 29 b4 24 e0 00 00 	movaps XMMWORD PTR [rsp+0xe0],xmm6
   1808548d8:	00 
   1808548d9:	48 8d 54 24 50       	lea    rdx,[rsp+0x50]
   1808548de:	0f 29 bc 24 d0 00 00 	movaps XMMWORD PTR [rsp+0xd0],xmm7
   1808548e5:	00 
   1808548e6:	49 8b ce             	mov    rcx,r14
   1808548e9:	44 0f 29 84 24 c0 00 	movaps XMMWORD PTR [rsp+0xc0],xmm8
   1808548f0:	00 00 
   1808548f2:	e8 79 62 fd ff       	call   0x18082ab70
   1808548f7:	f3 44 0f 10 44 24 50 	movss  xmm8,DWORD PTR [rsp+0x50]
   1808548fe:	0f 57 f6             	xorps  xmm6,xmm6
   180854901:	41 0f 2e f0          	ucomiss xmm6,xmm8
   180854905:	f3 0f 10 7c 24 54    	movss  xmm7,DWORD PTR [rsp+0x54]
   18085490b:	7a 16                	jp     0x180854923
   18085490d:	75 14                	jne    0x180854923
   18085490f:	0f 2e f7             	ucomiss xmm6,xmm7
   180854912:	7a 0f                	jp     0x180854923
   180854914:	75 0d                	jne    0x180854923
   180854916:	0f 2e 74 24 58       	ucomiss xmm6,DWORD PTR [rsp+0x58]
   18085491b:	7a 06                	jp     0x180854923
   18085491d:	0f 84 7a 05 00 00    	je     0x180854e9d
   180854923:	4c 89 ac 24 f8 00 00 	mov    QWORD PTR [rsp+0xf8],r13
   18085492a:	00 
   18085492b:	41 0f 28 c0          	movaps xmm0,xmm8
   18085492f:	44 0f 29 8c 24 b0 00 	movaps XMMWORD PTR [rsp+0xb0],xmm9
   180854936:	00 00 
   180854938:	45 33 ed             	xor    r13d,r13d
   18085493b:	f3 41 0f 59 c0       	mulss  xmm0,xmm8
   180854940:	0f 28 cf             	movaps xmm1,xmm7
   180854943:	4d 89 ae 24 17 00 00 	mov    QWORD PTR [r14+0x1724],r13
   18085494a:	f3 0f 59 cf          	mulss  xmm1,xmm7
   18085494e:	44 89 6c 24 48       	mov    DWORD PTR [rsp+0x48],r13d
   180854953:	44 0f 29 94 24 a0 00 	movaps XMMWORD PTR [rsp+0xa0],xmm10
   18085495a:	00 00 
   18085495c:	44 0f 29 9c 24 90 00 	movaps XMMWORD PTR [rsp+0x90],xmm11
   180854963:	00 00 
   180854965:	f3 0f 58 ce          	addss  xmm1,xmm6
   180854969:	f3 44 0f 11 44 24 40 	movss  DWORD PTR [rsp+0x40],xmm8
   180854970:	f3 0f 11 7c 24 44    	movss  DWORD PTR [rsp+0x44],xmm7
   180854976:	44 0f 29 ac 24 80 00 	movaps XMMWORD PTR [rsp+0x80],xmm13
   18085497d:	00 00 
   18085497f:	f3 0f 58 c8          	addss  xmm1,xmm0
   180854983:	0f 57 c0             	xorps  xmm0,xmm0
   180854986:	0f 2e c1             	ucomiss xmm0,xmm1
   180854989:	77 09                	ja     0x180854994
   18085498b:	0f 57 c0             	xorps  xmm0,xmm0
   18085498e:	f3 0f 51 c1          	sqrtss xmm0,xmm1
   180854992:	eb 08                	jmp    0x18085499c
   180854994:	0f 28 c1             	movaps xmm0,xmm1
   180854997:	e8 ec b2 0a 02       	call   0x1828ffc88
   18085499c:	f3 44 0f 10 2d f7 6b 	movss  xmm13,DWORD PTR [rip+0x21a6bf7]        # 0x1829fb59c
   1808549a3:	1a 02 
   1808549a5:	44 0f 2f e8          	comiss xmm13,xmm0
   1808549a9:	77 37                	ja     0x1808549e2
   1808549ab:	0f 2f 05 ee 6c 1a 02 	comiss xmm0,DWORD PTR [rip+0x21a6cee]        # 0x1829fb6a0
   1808549b2:	77 2e                	ja     0x1808549e2
   1808549b4:	f3 0f 10 0d 48 6c 1a 	movss  xmm1,DWORD PTR [rip+0x21a6c48]        # 0x1829fb604
   1808549bb:	02 
   1808549bc:	f3 0f 5e c8          	divss  xmm1,xmm0
   1808549c0:	f3 44 0f 59 c1       	mulss  xmm8,xmm1
   1808549c5:	f3 0f 59 f9          	mulss  xmm7,xmm1
   1808549c9:	f3 0f 59 ce          	mulss  xmm1,xmm6
   1808549cd:	f3 44 0f 11 44 24 40 	movss  DWORD PTR [rsp+0x40],xmm8
   1808549d4:	f3 0f 11 7c 24 44    	movss  DWORD PTR [rsp+0x44],xmm7
   1808549da:	f3 0f 11 4c 24 48    	movss  DWORD PTR [rsp+0x48],xmm1
   1808549e0:	eb 18                	jmp    0x1808549fa
   1808549e2:	0f 2e c6             	ucomiss xmm0,xmm6
   1808549e5:	7a 09                	jp     0x1808549f0
   1808549e7:	75 07                	jne    0x1808549f0
   1808549e9:	4c 89 6c 24 40       	mov    QWORD PTR [rsp+0x40],r13
   1808549ee:	eb 0a                	jmp    0x1808549fa
   1808549f0:	48 8d 4c 24 40       	lea    rcx,[rsp+0x40]
   1808549f5:	e8 a6 03 da 01       	call   0x1825f4da0
   1808549fa:	49 8d 8e a8 17 00 00 	lea    rcx,[r14+0x17a8]
   180854a01:	45 33 c9             	xor    r9d,r9d
   180854a04:	4c 8d 44 24 30       	lea    r8,[rsp+0x30]
   180854a09:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   180854a0e:	e8 9d ee d9 01       	call   0x1825f38b0
   180854a13:	f3 0f 10 7c 24 24    	movss  xmm7,DWORD PTR [rsp+0x24]
   180854a19:	f3 44 0f 10 4c 24 20 	movss  xmm9,DWORD PTR [rsp+0x20]
   180854a20:	0f 28 cf             	movaps xmm1,xmm7
   180854a23:	f3 0f 59 cf          	mulss  xmm1,xmm7
   180854a27:	41 0f 28 c1          	movaps xmm0,xmm9
   180854a2b:	44 89 6c 24 28       	mov    DWORD PTR [rsp+0x28],r13d
   180854a30:	f3 41 0f 59 c1       	mulss  xmm0,xmm9
   180854a35:	f3 0f 58 ce          	addss  xmm1,xmm6
   180854a39:	f3 0f 58 c8          	addss  xmm1,xmm0
   180854a3d:	0f 57 c0             	xorps  xmm0,xmm0
   180854a40:	0f 2e c1             	ucomiss xmm0,xmm1
   180854a43:	77 09                	ja     0x180854a4e
   180854a45:	0f 57 c0             	xorps  xmm0,xmm0
   180854a48:	f3 0f 51 c1          	sqrtss xmm0,xmm1
   180854a4c:	eb 08                	jmp    0x180854a56
   180854a4e:	0f 28 c1             	movaps xmm0,xmm1
   180854a51:	e8 32 b2 0a 02       	call   0x1828ffc88
   180854a56:	44 0f 2f e8          	comiss xmm13,xmm0
   180854a5a:	77 37                	ja     0x180854a93
   180854a5c:	0f 2f 05 3d 6c 1a 02 	comiss xmm0,DWORD PTR [rip+0x21a6c3d]        # 0x1829fb6a0
   180854a63:	77 2e                	ja     0x180854a93
   180854a65:	f3 0f 10 0d 97 6b 1a 	movss  xmm1,DWORD PTR [rip+0x21a6b97]        # 0x1829fb604
   180854a6c:	02 
   180854a6d:	f3 0f 5e c8          	divss  xmm1,xmm0
   180854a71:	f3 44 0f 59 c9       	mulss  xmm9,xmm1
   180854a76:	f3 0f 59 f9          	mulss  xmm7,xmm1
   180854a7a:	f3 0f 59 ce          	mulss  xmm1,xmm6
   180854a7e:	f3 44 0f 11 4c 24 20 	movss  DWORD PTR [rsp+0x20],xmm9
   180854a85:	f3 0f 11 7c 24 24    	movss  DWORD PTR [rsp+0x24],xmm7
   180854a8b:	f3 0f 11 4c 24 28    	movss  DWORD PTR [rsp+0x28],xmm1
   180854a91:	eb 34                	jmp    0x180854ac7
   180854a93:	0f 2e c6             	ucomiss xmm0,xmm6
   180854a96:	7a 18                	jp     0x180854ab0
   180854a98:	75 16                	jne    0x180854ab0
   180854a9a:	45 0f 57 c9          	xorps  xmm9,xmm9
   180854a9e:	0f 57 ff             	xorps  xmm7,xmm7
   180854aa1:	f3 44 0f 11 4c 24 20 	movss  DWORD PTR [rsp+0x20],xmm9
   180854aa8:	f3 0f 11 7c 24 24    	movss  DWORD PTR [rsp+0x24],xmm7
   180854aae:	eb 17                	jmp    0x180854ac7
   180854ab0:	48 8d 4c 24 20       	lea    rcx,[rsp+0x20]
   180854ab5:	e8 e6 02 da 01       	call   0x1825f4da0
   180854aba:	f3 0f 10 7c 24 24    	movss  xmm7,DWORD PTR [rsp+0x24]
   180854ac0:	f3 44 0f 10 4c 24 20 	movss  xmm9,DWORD PTR [rsp+0x20]
   180854ac7:	f3 44 0f 10 5c 24 34 	movss  xmm11,DWORD PTR [rsp+0x34]
   180854ace:	45 0f 57 c0          	xorps  xmm8,xmm8
   180854ad2:	f3 44 0f 10 54 24 30 	movss  xmm10,DWORD PTR [rsp+0x30]
   180854ad9:	41 0f 28 cb          	movaps xmm1,xmm11
   180854add:	f3 41 0f 59 cb       	mulss  xmm1,xmm11
   180854ae2:	41 0f 28 c2          	movaps xmm0,xmm10
   180854ae6:	f3 41 0f 59 c2       	mulss  xmm0,xmm10
   180854aeb:	f3 0f 58 ce          	addss  xmm1,xmm6
   180854aef:	f3 44 0f 11 44 24 38 	movss  DWORD PTR [rsp+0x38],xmm8
   180854af6:	f3 0f 58 c8          	addss  xmm1,xmm0
   180854afa:	0f 57 c0             	xorps  xmm0,xmm0
   180854afd:	0f 2e c1             	ucomiss xmm0,xmm1
   180854b00:	77 09                	ja     0x180854b0b
   180854b02:	0f 57 c0             	xorps  xmm0,xmm0
   180854b05:	f3 0f 51 c1          	sqrtss xmm0,xmm1
   180854b09:	eb 08                	jmp    0x180854b13
   180854b0b:	0f 28 c1             	movaps xmm0,xmm1
   180854b0e:	e8 75 b1 0a 02       	call   0x1828ffc88
   180854b13:	44 0f 2f e8          	comiss xmm13,xmm0
   180854b17:	44 0f 28 ac 24 80 00 	movaps xmm13,XMMWORD PTR [rsp+0x80]
   180854b1e:	00 00 
   180854b20:	77 3d                	ja     0x180854b5f
   180854b22:	0f 2f 05 77 6b 1a 02 	comiss xmm0,DWORD PTR [rip+0x21a6b77]        # 0x1829fb6a0
   180854b29:	77 34                	ja     0x180854b5f
   180854b2b:	f3 44 0f 10 05 d0 6a 	movss  xmm8,DWORD PTR [rip+0x21a6ad0]        # 0x1829fb604
   180854b32:	1a 02 
   180854b34:	f3 44 0f 5e c0       	divss  xmm8,xmm0
   180854b39:	f3 45 0f 59 d0       	mulss  xmm10,xmm8
   180854b3e:	f3 45 0f 59 d8       	mulss  xmm11,xmm8
   180854b43:	f3 44 0f 59 c6       	mulss  xmm8,xmm6
   180854b48:	f3 44 0f 11 54 24 30 	movss  DWORD PTR [rsp+0x30],xmm10
   180854b4f:	f3 44 0f 11 5c 24 34 	movss  DWORD PTR [rsp+0x34],xmm11
   180854b56:	f3 44 0f 11 44 24 38 	movss  DWORD PTR [rsp+0x38],xmm8
   180854b5d:	eb 4b                	jmp    0x180854baa
   180854b5f:	0f 2e c6             	ucomiss xmm0,xmm6
   180854b62:	7a 1a                	jp     0x180854b7e
   180854b64:	75 18                	jne    0x180854b7e
   180854b66:	45 0f 57 d2          	xorps  xmm10,xmm10
   180854b6a:	45 0f 57 db          	xorps  xmm11,xmm11
   180854b6e:	f3 44 0f 11 54 24 30 	movss  DWORD PTR [rsp+0x30],xmm10
   180854b75:	f3 44 0f 11 5c 24 34 	movss  DWORD PTR [rsp+0x34],xmm11
   180854b7c:	eb 2c                	jmp    0x180854baa
   180854b7e:	48 8d 4c 24 30       	lea    rcx,[rsp+0x30]
   180854b83:	e8 18 02 da 01       	call   0x1825f4da0
   180854b88:	f3 44 0f 10 44 24 38 	movss  xmm8,DWORD PTR [rsp+0x38]
   180854b8f:	f3 44 0f 10 5c 24 34 	movss  xmm11,DWORD PTR [rsp+0x34]
   180854b96:	f3 44 0f 10 54 24 30 	movss  xmm10,DWORD PTR [rsp+0x30]
   180854b9d:	f3 0f 10 7c 24 24    	movss  xmm7,DWORD PTR [rsp+0x24]
   180854ba3:	f3 44 0f 10 4c 24 20 	movss  xmm9,DWORD PTR [rsp+0x20]
   180854baa:	f3 0f 10 5c 24 44    	movss  xmm3,DWORD PTR [rsp+0x44]
   180854bb0:	f3 44 0f 59 4c 24 40 	mulss  xmm9,DWORD PTR [rsp+0x40]
   180854bb7:	f3 44 0f 59 54 24 40 	mulss  xmm10,DWORD PTR [rsp+0x40]
   180854bbe:	f3 0f 10 44 24 28    	movss  xmm0,DWORD PTR [rsp+0x28]
   180854bc4:	f3 0f 59 44 24 48    	mulss  xmm0,DWORD PTR [rsp+0x48]
   180854bca:	f3 44 0f 59 44 24 48 	mulss  xmm8,DWORD PTR [rsp+0x48]
   180854bd1:	f3 0f 59 fb          	mulss  xmm7,xmm3
   180854bd5:	f3 41 0f 59 db       	mulss  xmm3,xmm11
   180854bda:	44 0f 28 9c 24 90 00 	movaps xmm11,XMMWORD PTR [rsp+0x90]
   180854be1:	00 00 
   180854be3:	f3 0f 58 f8          	addss  xmm7,xmm0
   180854be7:	f3 41 0f 58 d8       	addss  xmm3,xmm8
   180854bec:	f3 41 0f 58 f9       	addss  xmm7,xmm9
   180854bf1:	44 0f 28 8c 24 b0 00 	movaps xmm9,XMMWORD PTR [rsp+0xb0]
   180854bf8:	00 00 
   180854bfa:	f3 41 0f 58 da       	addss  xmm3,xmm10
   180854bff:	44 0f 28 94 24 a0 00 	movaps xmm10,XMMWORD PTR [rsp+0xa0]
   180854c06:	00 00 
   180854c08:	0f 2f fe             	comiss xmm7,xmm6
   180854c0b:	f3 41 0f 11 9e 28 17 	movss  DWORD PTR [r14+0x1728],xmm3
   180854c12:	00 00 
   180854c14:	f3 41 0f 11 be 24 17 	movss  DWORD PTR [r14+0x1724],xmm7
   180854c1b:	00 00 
   180854c1d:	76 0a                	jbe    0x180854c29
   180854c1f:	49 83 8e 30 17 00 00 	or     QWORD PTR [r14+0x1730],0x8
   180854c26:	08 
   180854c27:	eb 0d                	jmp    0x180854c36
   180854c29:	0f 2f f7             	comiss xmm6,xmm7
   180854c2c:	76 08                	jbe    0x180854c36
   180854c2e:	49 83 8e 30 17 00 00 	or     QWORD PTR [r14+0x1730],0x10
   180854c35:	10 
   180854c36:	0f 2f de             	comiss xmm3,xmm6
   180854c39:	76 0d                	jbe    0x180854c48
   180854c3b:	49 81 8e 30 17 00 00 	or     QWORD PTR [r14+0x1730],0x200
   180854c42:	00 02 00 00 
   180854c46:	eb 10                	jmp    0x180854c58
   180854c48:	0f 2f f3             	comiss xmm6,xmm3
   180854c4b:	76 0b                	jbe    0x180854c58
   180854c4d:	49 81 8e 30 17 00 00 	or     QWORD PTR [r14+0x1730],0x400
   180854c54:	00 04 00 00 
   180854c58:	41 f6 86 c8 17 00 00 	test   BYTE PTR [r14+0x17c8],0x1
   180854c5f:	01 
   180854c60:	0f 85 2f 02 00 00    	jne    0x180854e95
   180854c66:	49 8b ce             	mov    rcx,r14
   180854c69:	4c 89 bc 24 f0 00 00 	mov    QWORD PTR [rsp+0xf0],r15
   180854c70:	00 
   180854c71:	e8 0a 42 da ff       	call   0x1805f8e80
   180854c76:	33 d2                	xor    edx,edx
   180854c78:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180854c7b:	4c 8b 41 20          	mov    r8,QWORD PTR [rcx+0x20]
   180854c7f:	48 8b c8             	mov    rcx,rax
   180854c82:	41 ff d0             	call   r8
   180854c85:	48 8b c8             	mov    rcx,rax
   180854c88:	4c 8b f8             	mov    r15,rax
   180854c8b:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   180854c8e:	ff 92 a0 00 00 00    	call   QWORD PTR [rdx+0xa0]
   180854c94:	48 85 c0             	test   rax,rax
   180854c97:	0f 84 f0 01 00 00    	je     0x180854e8d
   180854c9d:	49 8b 17             	mov    rdx,QWORD PTR [r15]
   180854ca0:	49 8b cf             	mov    rcx,r15
   180854ca3:	ff 92 a0 00 00 00    	call   QWORD PTR [rdx+0xa0]
   180854ca9:	8b 48 10             	mov    ecx,DWORD PTR [rax+0x10]
   180854cac:	ff c9                	dec    ecx
   180854cae:	f7 c1 fd ff ff ff    	test   ecx,0xfffffffd
   180854cb4:	0f 85 d3 01 00 00    	jne    0x180854e8d
   180854cba:	49 8b 07             	mov    rax,QWORD PTR [r15]
   180854cbd:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   180854cc2:	48 89 9c 24 10 01 00 	mov    QWORD PTR [rsp+0x110],rbx
   180854cc9:	00 
   180854cca:	49 8b cf             	mov    rcx,r15
   180854ccd:	48 89 b4 24 08 01 00 	mov    QWORD PTR [rsp+0x108],rsi
   180854cd4:	00 
   180854cd5:	48 89 bc 24 00 01 00 	mov    QWORD PTR [rsp+0x100],rdi
   180854cdc:	00 
   180854cdd:	49 8b be 68 18 00 00 	mov    rdi,QWORD PTR [r14+0x1868]
   180854ce4:	ff 90 b8 00 00 00    	call   QWORD PTR [rax+0xb8]
   180854cea:	49 8b ce             	mov    rcx,r14
   180854ced:	48 8b f0             	mov    rsi,rax
   180854cf0:	e8 9b 47 5e 00       	call   0x180e39490
   180854cf5:	48 8b cf             	mov    rcx,rdi
   180854cf8:	48 8b d8             	mov    rbx,rax
   180854cfb:	e8 a0 c4 33 00       	call   0x180b911a0
   180854d00:	f3 0f 10 4e 08       	movss  xmm1,DWORD PTR [rsi+0x8]
   180854d05:	f3 0f 58 43 08       	addss  xmm0,DWORD PTR [rbx+0x8]
   180854d0a:	48 8b b4 24 08 01 00 	mov    rsi,QWORD PTR [rsp+0x108]
   180854d11:	00 
   180854d12:	0f 2f c8             	comiss xmm1,xmm0
   180854d15:	0f 86 62 01 00 00    	jbe    0x180854e7d
   180854d1b:	41 c6 86 b8 17 00 00 	mov    BYTE PTR [r14+0x17b8],0x1
   180854d22:	01 
   180854d23:	48 8d 54 24 6c       	lea    rdx,[rsp+0x6c]
   180854d28:	49 8b 07             	mov    rax,QWORD PTR [r15]
   180854d2b:	49 8b cf             	mov    rcx,r15
   180854d2e:	ff 90 b8 00 00 00    	call   QWORD PTR [rax+0xb8]
   180854d34:	49 8b ce             	mov    rcx,r14
   180854d37:	48 8b d8             	mov    rbx,rax
   180854d3a:	e8 51 47 5e 00       	call   0x180e39490
   180854d3f:	f3 0f 10 53 08       	movss  xmm2,DWORD PTR [rbx+0x8]
   180854d44:	48 8d 4c 24 60       	lea    rcx,[rsp+0x60]
   180854d49:	f3 0f 10 4b 04       	movss  xmm1,DWORD PTR [rbx+0x4]
   180854d4e:	f3 0f 10 03          	movss  xmm0,DWORD PTR [rbx]
   180854d52:	f3 0f 5c 50 08       	subss  xmm2,DWORD PTR [rax+0x8]
   180854d57:	f3 0f 5c 48 04       	subss  xmm1,DWORD PTR [rax+0x4]
   180854d5c:	f3 0f 5c 00          	subss  xmm0,DWORD PTR [rax]
   180854d60:	f3 0f 11 54 24 68    	movss  DWORD PTR [rsp+0x68],xmm2
   180854d66:	f3 0f 11 4c 24 64    	movss  DWORD PTR [rsp+0x64],xmm1
   180854d6c:	f3 0f 11 44 24 60    	movss  DWORD PTR [rsp+0x60],xmm0
   180854d72:	e8 79 ae 4e 01       	call   0x181d3fbf0
   180854d77:	f3 41 0f 11 86 ac 17 	movss  DWORD PTR [r14+0x17ac],xmm0
   180854d7e:	00 00 
   180854d80:	33 d2                	xor    edx,edx
   180854d82:	49 8b 9e f8 0e 00 00 	mov    rbx,QWORD PTR [r14+0xef8]
   180854d89:	48 8b cb             	mov    rcx,rbx
   180854d8c:	e8 4f c7 df ff       	call   0x1806514e0
   180854d91:	85 c0                	test   eax,eax
   180854d93:	79 05                	jns    0x180854d9a
   180854d95:	49 8b dd             	mov    rbx,r13
   180854d98:	eb 0f                	jmp    0x180854da9
   180854d9a:	48 63 c8             	movsxd rcx,eax
   180854d9d:	48 8b 43 70          	mov    rax,QWORD PTR [rbx+0x70]
   180854da1:	48 c1 e1 05          	shl    rcx,0x5
   180854da5:	48 8b 1c 01          	mov    rbx,QWORD PTR [rcx+rax*1]
   180854da9:	49 8b 8e 68 18 00 00 	mov    rcx,QWORD PTR [r14+0x1868]
   180854db0:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180854db3:	ff 90 48 06 00 00    	call   QWORD PTR [rax+0x648]
   180854db9:	48 85 c0             	test   rax,rax
   180854dbc:	0f 85 9d 00 00 00    	jne    0x180854e5f
   180854dc2:	4c 8d 05 9f 76 19 02 	lea    r8,[rip+0x219769f]        # 0x1829ec468
   180854dc9:	48 8d 55 38          	lea    rdx,[rbp+0x38]
   180854dcd:	48 8d 4b 2c          	lea    rcx,[rbx+0x2c]
   180854dd1:	e8 2a 27 a0 ff       	call   0x180257500
   180854dd6:	44 38 28             	cmp    BYTE PTR [rax],r13b
   180854dd9:	7e 78                	jle    0x180854e53
   180854ddb:	8b 4b 08             	mov    ecx,DWORD PTR [rbx+0x8]
   180854dde:	83 f9 ff             	cmp    ecx,0xffffffff
   180854de1:	74 4a                	je     0x180854e2d
   180854de3:	4c 8b 05 56 b3 1a 03 	mov    r8,QWORD PTR [rip+0x31ab356]        # 0x183a00140
   180854dea:	4d 85 c0             	test   r8,r8
   180854ded:	74 3e                	je     0x180854e2d
   180854def:	83 f9 fe             	cmp    ecx,0xfffffffe
   180854df2:	74 2e                	je     0x180854e22
   180854df4:	8b c1                	mov    eax,ecx
   180854df6:	25 ff 7f 00 00       	and    eax,0x7fff
   180854dfb:	8b d0                	mov    edx,eax
   180854dfd:	48 c1 e8 09          	shr    rax,0x9
   180854e01:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   180854e05:	4d 85 c9             	test   r9,r9
   180854e08:	74 18                	je     0x180854e22
   180854e0a:	81 e2 ff 01 00 00    	and    edx,0x1ff
   180854e10:	48 6b c2 70          	imul   rax,rdx,0x70
   180854e14:	49 03 c1             	add    rax,r9
   180854e17:	74 09                	je     0x180854e22
   180854e19:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   180854e1c:	49 0f 45 c5          	cmovne rax,r13
   180854e20:	eb 03                	jmp    0x180854e25
   180854e22:	49 8b c5             	mov    rax,r13
   180854e25:	48 85 c0             	test   rax,rax
   180854e28:	74 03                	je     0x180854e2d
   180854e2a:	4c 8b 28             	mov    r13,QWORD PTR [rax]
   180854e2d:	49 8b 55 10          	mov    rdx,QWORD PTR [r13+0x10]
   180854e31:	48 8d 4d 48          	lea    rcx,[rbp+0x48]
   180854e35:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180854e38:	e8 73 90 1c 00       	call   0x180a1deb0
   180854e3d:	4c 8d 45 48          	lea    r8,[rbp+0x48]
   180854e41:	48 8d 55 40          	lea    rdx,[rbp+0x40]
   180854e45:	48 8d 4b 2c          	lea    rcx,[rbx+0x2c]
   180854e49:	e8 b2 26 a0 ff       	call   0x180257500
   180854e4e:	80 38 ff             	cmp    BYTE PTR [rax],0xff
   180854e51:	74 0c                	je     0x180854e5f
   180854e53:	49 8b ce             	mov    rcx,r14
   180854e56:	e8 35 84 fb ff       	call   0x18080d290
   180854e5b:	84 c0                	test   al,al
   180854e5d:	74 1e                	je     0x180854e7d
   180854e5f:	48 b8 00 00 00 00 00 	movabs rax,0x1000000000000
   180854e66:	00 01 00 
   180854e69:	49 09 86 38 17 00 00 	or     QWORD PTR [r14+0x1738],rax
   180854e70:	f3 0f 10 05 f0 75 19 	movss  xmm0,DWORD PTR [rip+0x21975f0]        # 0x1829ec468
   180854e77:	02 
   180854e78:	f3 0f 11 43 2c       	movss  DWORD PTR [rbx+0x2c],xmm0
   180854e7d:	48 8b bc 24 00 01 00 	mov    rdi,QWORD PTR [rsp+0x100]
   180854e84:	00 
   180854e85:	48 8b 9c 24 10 01 00 	mov    rbx,QWORD PTR [rsp+0x110]
   180854e8c:	00 
   180854e8d:	4c 8b bc 24 f0 00 00 	mov    r15,QWORD PTR [rsp+0xf0]
   180854e94:	00 
   180854e95:	4c 8b ac 24 f8 00 00 	mov    r13,QWORD PTR [rsp+0xf8]
   180854e9c:	00 
   180854e9d:	0f 28 b4 24 e0 00 00 	movaps xmm6,XMMWORD PTR [rsp+0xe0]
   180854ea4:	00 
   180854ea5:	0f 28 bc 24 d0 00 00 	movaps xmm7,XMMWORD PTR [rsp+0xd0]
   180854eac:	00 
   180854ead:	44 0f 28 84 24 c0 00 	movaps xmm8,XMMWORD PTR [rsp+0xc0]
   180854eb4:	00 00 
   180854eb6:	48 81 c4 18 01 00 00 	add    rsp,0x118
   180854ebd:	41 5e                	pop    r14
   180854ebf:	5d                   	pop    rbp
   180854ec0:	c3                   	ret
