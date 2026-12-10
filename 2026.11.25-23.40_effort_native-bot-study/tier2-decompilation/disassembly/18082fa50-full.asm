
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082fa50 <.text+0x82ea50>:
   18082fa50:	40 55                	rex push rbp
   18082fa52:	41 56                	push   r14
   18082fa54:	48 8d 6c 24 e8       	lea    rbp,[rsp-0x18]
   18082fa59:	48 81 ec 18 01 00 00 	sub    rsp,0x118
   18082fa60:	48 8b 05 29 2e 43 03 	mov    rax,QWORD PTR [rip+0x3432e29]        # 0x183c62890
   18082fa67:	4c 8b f1             	mov    r14,rcx
   18082fa6a:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   18082fa6e:	0f 85 82 06 00 00    	jne    0x1808300f6
   18082fa74:	e8 17 d1 5e 00       	call   0x180e1cb90
   18082fa79:	f3 0f 10 00          	movss  xmm0,DWORD PTR [rax]
   18082fa7d:	41 0f 2e 86 84 17 00 	ucomiss xmm0,DWORD PTR [r14+0x1784]
   18082fa84:	00 
   18082fa85:	7a 24                	jp     0x18082faab
   18082fa87:	75 22                	jne    0x18082faab
   18082fa89:	f3 0f 10 40 04       	movss  xmm0,DWORD PTR [rax+0x4]
   18082fa8e:	41 0f 2e 86 88 17 00 	ucomiss xmm0,DWORD PTR [r14+0x1788]
   18082fa95:	00 
   18082fa96:	7a 13                	jp     0x18082faab
   18082fa98:	75 11                	jne    0x18082faab
   18082fa9a:	f3 0f 10 40 08       	movss  xmm0,DWORD PTR [rax+0x8]
   18082fa9f:	41 0f 2e 86 8c 17 00 	ucomiss xmm0,DWORD PTR [r14+0x178c]
   18082faa6:	00 
   18082faa7:	7a 02                	jp     0x18082faab
   18082faa9:	74 27                	je     0x18082fad2
   18082faab:	49 8b ce             	mov    rcx,r14
   18082faae:	e8 dd d0 5e 00       	call   0x180e1cb90
   18082fab3:	f2 0f 10 00          	movsd  xmm0,QWORD PTR [rax]
   18082fab7:	f2 41 0f 11 86 84 17 	movsd  QWORD PTR [r14+0x1784],xmm0
   18082fabe:	00 00 
   18082fac0:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
   18082fac3:	41 89 86 8c 17 00 00 	mov    DWORD PTR [r14+0x178c],eax
   18082faca:	41 c6 86 50 0d 00 00 	mov    BYTE PTR [r14+0xd50],0x1
   18082fad1:	01 
   18082fad2:	48 b8 00 00 00 00 00 	movabs rax,0x100000000000
   18082fad9:	10 00 00 
   18082fadc:	49 85 86 30 17 00 00 	test   QWORD PTR [r14+0x1730],rax
   18082fae3:	0f 85 0d 06 00 00    	jne    0x1808300f6
   18082fae9:	49 8b 8e 68 18 00 00 	mov    rcx,QWORD PTR [r14+0x1868]
   18082faf0:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18082faf3:	ff 90 30 05 00 00    	call   QWORD PTR [rax+0x530]
   18082faf9:	84 c0                	test   al,al
   18082fafb:	0f 84 f5 05 00 00    	je     0x1808300f6
   18082fb01:	49 8b ce             	mov    rcx,r14
   18082fb04:	e8 07 a7 fe ff       	call   0x18081a210
   18082fb09:	84 c0                	test   al,al
   18082fb0b:	0f 84 e5 05 00 00    	je     0x1808300f6

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082fb11 <.text+0x82eb11>:
   18082fb11:	0f 29 b4 24 e0 00 00 	movaps XMMWORD PTR [rsp+0xe0],xmm6
   18082fb18:	00 
   18082fb19:	48 8d 54 24 50       	lea    rdx,[rsp+0x50]
   18082fb1e:	0f 29 bc 24 d0 00 00 	movaps XMMWORD PTR [rsp+0xd0],xmm7
   18082fb25:	00 
   18082fb26:	49 8b ce             	mov    rcx,r14
   18082fb29:	44 0f 29 84 24 c0 00 	movaps XMMWORD PTR [rsp+0xc0],xmm8
   18082fb30:	00 00 
   18082fb32:	e8 79 24 fd ff       	call   0x180801fb0
   18082fb37:	f3 44 0f 10 44 24 50 	movss  xmm8,DWORD PTR [rsp+0x50]
   18082fb3e:	0f 57 f6             	xorps  xmm6,xmm6
   18082fb41:	41 0f 2e f0          	ucomiss xmm6,xmm8
   18082fb45:	f3 0f 10 7c 24 54    	movss  xmm7,DWORD PTR [rsp+0x54]
   18082fb4b:	7a 16                	jp     0x18082fb63
   18082fb4d:	75 14                	jne    0x18082fb63
   18082fb4f:	0f 2e f7             	ucomiss xmm6,xmm7
   18082fb52:	7a 0f                	jp     0x18082fb63
   18082fb54:	75 0d                	jne    0x18082fb63
   18082fb56:	0f 2e 74 24 58       	ucomiss xmm6,DWORD PTR [rsp+0x58]
   18082fb5b:	7a 06                	jp     0x18082fb63
   18082fb5d:	0f 84 7a 05 00 00    	je     0x1808300dd

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082fb63 <.text+0x82eb63>:
   18082fb63:	4c 89 ac 24 f8 00 00 	mov    QWORD PTR [rsp+0xf8],r13
   18082fb6a:	00 
   18082fb6b:	41 0f 28 c0          	movaps xmm0,xmm8

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082fb6f <.text+0x82eb6f>:
   18082fb6f:	44 0f 29 8c 24 b0 00 	movaps XMMWORD PTR [rsp+0xb0],xmm9
   18082fb76:	00 00 
   18082fb78:	45 33 ed             	xor    r13d,r13d
   18082fb7b:	f3 41 0f 59 c0       	mulss  xmm0,xmm8
   18082fb80:	0f 28 cf             	movaps xmm1,xmm7
   18082fb83:	4d 89 ae 24 17 00 00 	mov    QWORD PTR [r14+0x1724],r13
   18082fb8a:	f3 0f 59 cf          	mulss  xmm1,xmm7
   18082fb8e:	44 89 6c 24 48       	mov    DWORD PTR [rsp+0x48],r13d
   18082fb93:	44 0f 29 94 24 a0 00 	movaps XMMWORD PTR [rsp+0xa0],xmm10
   18082fb9a:	00 00 
   18082fb9c:	44 0f 29 9c 24 90 00 	movaps XMMWORD PTR [rsp+0x90],xmm11
   18082fba3:	00 00 
   18082fba5:	f3 0f 58 ce          	addss  xmm1,xmm6
   18082fba9:	f3 44 0f 11 44 24 40 	movss  DWORD PTR [rsp+0x40],xmm8
   18082fbb0:	f3 0f 11 7c 24 44    	movss  DWORD PTR [rsp+0x44],xmm7

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082fbb6 <.text+0x82ebb6>:
   18082fbb6:	44 0f 29 ac 24 80 00 	movaps XMMWORD PTR [rsp+0x80],xmm13
   18082fbbd:	00 00 
   18082fbbf:	f3 0f 58 c8          	addss  xmm1,xmm0
   18082fbc3:	0f 57 c0             	xorps  xmm0,xmm0
   18082fbc6:	0f 2e c1             	ucomiss xmm0,xmm1
   18082fbc9:	77 09                	ja     0x18082fbd4
   18082fbcb:	0f 57 c0             	xorps  xmm0,xmm0
   18082fbce:	f3 0f 51 c1          	sqrtss xmm0,xmm1
   18082fbd2:	eb 08                	jmp    0x18082fbdc
   18082fbd4:	0f 28 c1             	movaps xmm0,xmm1
   18082fbd7:	e8 3c c4 0a 02       	call   0x1828dc018
   18082fbdc:	f3 44 0f 10 2d 07 77 	movss  xmm13,DWORD PTR [rip+0x21a7707]        # 0x1829d72ec
   18082fbe3:	1a 02 
   18082fbe5:	44 0f 2f e8          	comiss xmm13,xmm0
   18082fbe9:	77 37                	ja     0x18082fc22
   18082fbeb:	0f 2f 05 fe 77 1a 02 	comiss xmm0,DWORD PTR [rip+0x21a77fe]        # 0x1829d73f0
   18082fbf2:	77 2e                	ja     0x18082fc22
   18082fbf4:	f3 0f 10 0d 58 77 1a 	movss  xmm1,DWORD PTR [rip+0x21a7758]        # 0x1829d7354
   18082fbfb:	02 
   18082fbfc:	f3 0f 5e c8          	divss  xmm1,xmm0
   18082fc00:	f3 44 0f 59 c1       	mulss  xmm8,xmm1
   18082fc05:	f3 0f 59 f9          	mulss  xmm7,xmm1
   18082fc09:	f3 0f 59 ce          	mulss  xmm1,xmm6
   18082fc0d:	f3 44 0f 11 44 24 40 	movss  DWORD PTR [rsp+0x40],xmm8
   18082fc14:	f3 0f 11 7c 24 44    	movss  DWORD PTR [rsp+0x44],xmm7
   18082fc1a:	f3 0f 11 4c 24 48    	movss  DWORD PTR [rsp+0x48],xmm1
   18082fc20:	eb 18                	jmp    0x18082fc3a
   18082fc22:	0f 2e c6             	ucomiss xmm0,xmm6
   18082fc25:	7a 09                	jp     0x18082fc30
   18082fc27:	75 07                	jne    0x18082fc30
   18082fc29:	4c 89 6c 24 40       	mov    QWORD PTR [rsp+0x40],r13
   18082fc2e:	eb 0a                	jmp    0x18082fc3a
   18082fc30:	48 8d 4c 24 40       	lea    rcx,[rsp+0x40]
   18082fc35:	e8 f6 14 da 01       	call   0x1825d1130
   18082fc3a:	49 8d 8e a8 17 00 00 	lea    rcx,[r14+0x17a8]
   18082fc41:	45 33 c9             	xor    r9d,r9d
   18082fc44:	4c 8d 44 24 30       	lea    r8,[rsp+0x30]
   18082fc49:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   18082fc4e:	e8 ed ff d9 01       	call   0x1825cfc40
   18082fc53:	f3 0f 10 7c 24 24    	movss  xmm7,DWORD PTR [rsp+0x24]
   18082fc59:	f3 44 0f 10 4c 24 20 	movss  xmm9,DWORD PTR [rsp+0x20]
   18082fc60:	0f 28 cf             	movaps xmm1,xmm7
   18082fc63:	f3 0f 59 cf          	mulss  xmm1,xmm7
   18082fc67:	41 0f 28 c1          	movaps xmm0,xmm9
   18082fc6b:	44 89 6c 24 28       	mov    DWORD PTR [rsp+0x28],r13d
   18082fc70:	f3 41 0f 59 c1       	mulss  xmm0,xmm9
   18082fc75:	f3 0f 58 ce          	addss  xmm1,xmm6
   18082fc79:	f3 0f 58 c8          	addss  xmm1,xmm0
   18082fc7d:	0f 57 c0             	xorps  xmm0,xmm0
   18082fc80:	0f 2e c1             	ucomiss xmm0,xmm1
   18082fc83:	77 09                	ja     0x18082fc8e
   18082fc85:	0f 57 c0             	xorps  xmm0,xmm0
   18082fc88:	f3 0f 51 c1          	sqrtss xmm0,xmm1
   18082fc8c:	eb 08                	jmp    0x18082fc96
   18082fc8e:	0f 28 c1             	movaps xmm0,xmm1
   18082fc91:	e8 82 c3 0a 02       	call   0x1828dc018
   18082fc96:	44 0f 2f e8          	comiss xmm13,xmm0
   18082fc9a:	77 37                	ja     0x18082fcd3
   18082fc9c:	0f 2f 05 4d 77 1a 02 	comiss xmm0,DWORD PTR [rip+0x21a774d]        # 0x1829d73f0
   18082fca3:	77 2e                	ja     0x18082fcd3
   18082fca5:	f3 0f 10 0d a7 76 1a 	movss  xmm1,DWORD PTR [rip+0x21a76a7]        # 0x1829d7354
   18082fcac:	02 
   18082fcad:	f3 0f 5e c8          	divss  xmm1,xmm0
   18082fcb1:	f3 44 0f 59 c9       	mulss  xmm9,xmm1
   18082fcb6:	f3 0f 59 f9          	mulss  xmm7,xmm1
   18082fcba:	f3 0f 59 ce          	mulss  xmm1,xmm6
   18082fcbe:	f3 44 0f 11 4c 24 20 	movss  DWORD PTR [rsp+0x20],xmm9
   18082fcc5:	f3 0f 11 7c 24 24    	movss  DWORD PTR [rsp+0x24],xmm7
   18082fccb:	f3 0f 11 4c 24 28    	movss  DWORD PTR [rsp+0x28],xmm1
   18082fcd1:	eb 34                	jmp    0x18082fd07
   18082fcd3:	0f 2e c6             	ucomiss xmm0,xmm6
   18082fcd6:	7a 18                	jp     0x18082fcf0
   18082fcd8:	75 16                	jne    0x18082fcf0
   18082fcda:	45 0f 57 c9          	xorps  xmm9,xmm9
   18082fcde:	0f 57 ff             	xorps  xmm7,xmm7
   18082fce1:	f3 44 0f 11 4c 24 20 	movss  DWORD PTR [rsp+0x20],xmm9
   18082fce8:	f3 0f 11 7c 24 24    	movss  DWORD PTR [rsp+0x24],xmm7
   18082fcee:	eb 17                	jmp    0x18082fd07
   18082fcf0:	48 8d 4c 24 20       	lea    rcx,[rsp+0x20]
   18082fcf5:	e8 36 14 da 01       	call   0x1825d1130
   18082fcfa:	f3 0f 10 7c 24 24    	movss  xmm7,DWORD PTR [rsp+0x24]
   18082fd00:	f3 44 0f 10 4c 24 20 	movss  xmm9,DWORD PTR [rsp+0x20]
   18082fd07:	f3 44 0f 10 5c 24 34 	movss  xmm11,DWORD PTR [rsp+0x34]
   18082fd0e:	45 0f 57 c0          	xorps  xmm8,xmm8
   18082fd12:	f3 44 0f 10 54 24 30 	movss  xmm10,DWORD PTR [rsp+0x30]
   18082fd19:	41 0f 28 cb          	movaps xmm1,xmm11
   18082fd1d:	f3 41 0f 59 cb       	mulss  xmm1,xmm11
   18082fd22:	41 0f 28 c2          	movaps xmm0,xmm10
   18082fd26:	f3 41 0f 59 c2       	mulss  xmm0,xmm10
   18082fd2b:	f3 0f 58 ce          	addss  xmm1,xmm6
   18082fd2f:	f3 44 0f 11 44 24 38 	movss  DWORD PTR [rsp+0x38],xmm8
   18082fd36:	f3 0f 58 c8          	addss  xmm1,xmm0
   18082fd3a:	0f 57 c0             	xorps  xmm0,xmm0
   18082fd3d:	0f 2e c1             	ucomiss xmm0,xmm1
   18082fd40:	77 09                	ja     0x18082fd4b
   18082fd42:	0f 57 c0             	xorps  xmm0,xmm0
   18082fd45:	f3 0f 51 c1          	sqrtss xmm0,xmm1
   18082fd49:	eb 08                	jmp    0x18082fd53
   18082fd4b:	0f 28 c1             	movaps xmm0,xmm1
   18082fd4e:	e8 c5 c2 0a 02       	call   0x1828dc018
   18082fd53:	44 0f 2f e8          	comiss xmm13,xmm0
   18082fd57:	44 0f 28 ac 24 80 00 	movaps xmm13,XMMWORD PTR [rsp+0x80]
   18082fd5e:	00 00 
   18082fd60:	77 3d                	ja     0x18082fd9f

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082fd62 <.text+0x82ed62>:
   18082fd62:	0f 2f 05 87 76 1a 02 	comiss xmm0,DWORD PTR [rip+0x21a7687]        # 0x1829d73f0
   18082fd69:	77 34                	ja     0x18082fd9f
   18082fd6b:	f3 44 0f 10 05 e0 75 	movss  xmm8,DWORD PTR [rip+0x21a75e0]        # 0x1829d7354
   18082fd72:	1a 02 
   18082fd74:	f3 44 0f 5e c0       	divss  xmm8,xmm0
   18082fd79:	f3 45 0f 59 d0       	mulss  xmm10,xmm8
   18082fd7e:	f3 45 0f 59 d8       	mulss  xmm11,xmm8
   18082fd83:	f3 44 0f 59 c6       	mulss  xmm8,xmm6
   18082fd88:	f3 44 0f 11 54 24 30 	movss  DWORD PTR [rsp+0x30],xmm10
   18082fd8f:	f3 44 0f 11 5c 24 34 	movss  DWORD PTR [rsp+0x34],xmm11
   18082fd96:	f3 44 0f 11 44 24 38 	movss  DWORD PTR [rsp+0x38],xmm8
   18082fd9d:	eb 4b                	jmp    0x18082fdea
   18082fd9f:	0f 2e c6             	ucomiss xmm0,xmm6
   18082fda2:	7a 1a                	jp     0x18082fdbe
   18082fda4:	75 18                	jne    0x18082fdbe
   18082fda6:	45 0f 57 d2          	xorps  xmm10,xmm10
   18082fdaa:	45 0f 57 db          	xorps  xmm11,xmm11
   18082fdae:	f3 44 0f 11 54 24 30 	movss  DWORD PTR [rsp+0x30],xmm10
   18082fdb5:	f3 44 0f 11 5c 24 34 	movss  DWORD PTR [rsp+0x34],xmm11
   18082fdbc:	eb 2c                	jmp    0x18082fdea
   18082fdbe:	48 8d 4c 24 30       	lea    rcx,[rsp+0x30]
   18082fdc3:	e8 68 13 da 01       	call   0x1825d1130
   18082fdc8:	f3 44 0f 10 44 24 38 	movss  xmm8,DWORD PTR [rsp+0x38]
   18082fdcf:	f3 44 0f 10 5c 24 34 	movss  xmm11,DWORD PTR [rsp+0x34]
   18082fdd6:	f3 44 0f 10 54 24 30 	movss  xmm10,DWORD PTR [rsp+0x30]
   18082fddd:	f3 0f 10 7c 24 24    	movss  xmm7,DWORD PTR [rsp+0x24]
   18082fde3:	f3 44 0f 10 4c 24 20 	movss  xmm9,DWORD PTR [rsp+0x20]
   18082fdea:	f3 0f 10 5c 24 44    	movss  xmm3,DWORD PTR [rsp+0x44]
   18082fdf0:	f3 44 0f 59 4c 24 40 	mulss  xmm9,DWORD PTR [rsp+0x40]
   18082fdf7:	f3 44 0f 59 54 24 40 	mulss  xmm10,DWORD PTR [rsp+0x40]
   18082fdfe:	f3 0f 10 44 24 28    	movss  xmm0,DWORD PTR [rsp+0x28]
   18082fe04:	f3 0f 59 44 24 48    	mulss  xmm0,DWORD PTR [rsp+0x48]
   18082fe0a:	f3 44 0f 59 44 24 48 	mulss  xmm8,DWORD PTR [rsp+0x48]
   18082fe11:	f3 0f 59 fb          	mulss  xmm7,xmm3
   18082fe15:	f3 41 0f 59 db       	mulss  xmm3,xmm11
   18082fe1a:	44 0f 28 9c 24 90 00 	movaps xmm11,XMMWORD PTR [rsp+0x90]
   18082fe21:	00 00 
   18082fe23:	f3 0f 58 f8          	addss  xmm7,xmm0
   18082fe27:	f3 41 0f 58 d8       	addss  xmm3,xmm8
   18082fe2c:	f3 41 0f 58 f9       	addss  xmm7,xmm9
   18082fe31:	44 0f 28 8c 24 b0 00 	movaps xmm9,XMMWORD PTR [rsp+0xb0]
   18082fe38:	00 00 
   18082fe3a:	f3 41 0f 58 da       	addss  xmm3,xmm10
   18082fe3f:	44 0f 28 94 24 a0 00 	movaps xmm10,XMMWORD PTR [rsp+0xa0]
   18082fe46:	00 00 
   18082fe48:	0f 2f fe             	comiss xmm7,xmm6
   18082fe4b:	f3 41 0f 11 9e 28 17 	movss  DWORD PTR [r14+0x1728],xmm3
   18082fe52:	00 00 
   18082fe54:	f3 41 0f 11 be 24 17 	movss  DWORD PTR [r14+0x1724],xmm7
   18082fe5b:	00 00 
   18082fe5d:	76 0a                	jbe    0x18082fe69

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082fe5f <.text+0x82ee5f>:
   18082fe5f:	49 83 8e 30 17 00 00 	or     QWORD PTR [r14+0x1730],0x8
   18082fe66:	08 
   18082fe67:	eb 0d                	jmp    0x18082fe76
   18082fe69:	0f 2f f7             	comiss xmm6,xmm7
   18082fe6c:	76 08                	jbe    0x18082fe76
   18082fe6e:	49 83 8e 30 17 00 00 	or     QWORD PTR [r14+0x1730],0x10
   18082fe75:	10 
   18082fe76:	0f 2f de             	comiss xmm3,xmm6
   18082fe79:	76 0d                	jbe    0x18082fe88
   18082fe7b:	49 81 8e 30 17 00 00 	or     QWORD PTR [r14+0x1730],0x200
   18082fe82:	00 02 00 00 
   18082fe86:	eb 10                	jmp    0x18082fe98
   18082fe88:	0f 2f f3             	comiss xmm6,xmm3
   18082fe8b:	76 0b                	jbe    0x18082fe98
   18082fe8d:	49 81 8e 30 17 00 00 	or     QWORD PTR [r14+0x1730],0x400
   18082fe94:	00 04 00 00 
   18082fe98:	41 f6 86 c8 17 00 00 	test   BYTE PTR [r14+0x17c8],0x1
   18082fe9f:	01 
   18082fea0:	0f 85 2f 02 00 00    	jne    0x1808300d5
   18082fea6:	49 8b ce             	mov    rcx,r14

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082fea9 <.text+0x82eea9>:
   18082fea9:	4c 89 bc 24 f0 00 00 	mov    QWORD PTR [rsp+0xf0],r15
   18082feb0:	00 
   18082feb1:	e8 9a 2d dc ff       	call   0x1805f2c50
   18082feb6:	33 d2                	xor    edx,edx
   18082feb8:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   18082febb:	4c 8b 41 20          	mov    r8,QWORD PTR [rcx+0x20]
   18082febf:	48 8b c8             	mov    rcx,rax
   18082fec2:	41 ff d0             	call   r8
   18082fec5:	48 8b c8             	mov    rcx,rax
   18082fec8:	4c 8b f8             	mov    r15,rax
   18082fecb:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   18082fece:	ff 92 a0 00 00 00    	call   QWORD PTR [rdx+0xa0]
   18082fed4:	48 85 c0             	test   rax,rax
   18082fed7:	0f 84 f0 01 00 00    	je     0x1808300cd
   18082fedd:	49 8b 17             	mov    rdx,QWORD PTR [r15]
   18082fee0:	49 8b cf             	mov    rcx,r15
   18082fee3:	ff 92 a0 00 00 00    	call   QWORD PTR [rdx+0xa0]
   18082fee9:	8b 48 10             	mov    ecx,DWORD PTR [rax+0x10]
   18082feec:	ff c9                	dec    ecx
   18082feee:	f7 c1 fd ff ff ff    	test   ecx,0xfffffffd
   18082fef4:	0f 85 d3 01 00 00    	jne    0x1808300cd
   18082fefa:	49 8b 07             	mov    rax,QWORD PTR [r15]
   18082fefd:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082ff02 <.text+0x82ef02>:
   18082ff02:	48 89 9c 24 10 01 00 	mov    QWORD PTR [rsp+0x110],rbx
   18082ff09:	00 
   18082ff0a:	49 8b cf             	mov    rcx,r15

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082ff0d <.text+0x82ef0d>:
   18082ff0d:	48 89 b4 24 08 01 00 	mov    QWORD PTR [rsp+0x108],rsi
   18082ff14:	00 
   18082ff15:	48 89 bc 24 00 01 00 	mov    QWORD PTR [rsp+0x100],rdi
   18082ff1c:	00 
   18082ff1d:	49 8b be 68 18 00 00 	mov    rdi,QWORD PTR [r14+0x1868]
   18082ff24:	ff 90 b8 00 00 00    	call   QWORD PTR [rax+0xb8]
   18082ff2a:	49 8b ce             	mov    rcx,r14
   18082ff2d:	48 8b f0             	mov    rsi,rax
   18082ff30:	e8 5b cc 5e 00       	call   0x180e1cb90
   18082ff35:	48 8b cf             	mov    rcx,rdi
   18082ff38:	48 8b d8             	mov    rbx,rax
   18082ff3b:	e8 f0 ad 34 00       	call   0x180b7ad30
   18082ff40:	f3 0f 10 4e 08       	movss  xmm1,DWORD PTR [rsi+0x8]
   18082ff45:	f3 0f 58 43 08       	addss  xmm0,DWORD PTR [rbx+0x8]
   18082ff4a:	48 8b b4 24 08 01 00 	mov    rsi,QWORD PTR [rsp+0x108]
   18082ff51:	00 
   18082ff52:	0f 2f c8             	comiss xmm1,xmm0
   18082ff55:	0f 86 62 01 00 00    	jbe    0x1808300bd

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082ff5b <.text+0x82ef5b>:
   18082ff5b:	41 c6 86 b8 17 00 00 	mov    BYTE PTR [r14+0x17b8],0x1
   18082ff62:	01 
   18082ff63:	48 8d 54 24 6c       	lea    rdx,[rsp+0x6c]
   18082ff68:	49 8b 07             	mov    rax,QWORD PTR [r15]
   18082ff6b:	49 8b cf             	mov    rcx,r15
   18082ff6e:	ff 90 b8 00 00 00    	call   QWORD PTR [rax+0xb8]
   18082ff74:	49 8b ce             	mov    rcx,r14
   18082ff77:	48 8b d8             	mov    rbx,rax
   18082ff7a:	e8 11 cc 5e 00       	call   0x180e1cb90
   18082ff7f:	f3 0f 10 53 08       	movss  xmm2,DWORD PTR [rbx+0x8]
   18082ff84:	48 8d 4c 24 60       	lea    rcx,[rsp+0x60]
   18082ff89:	f3 0f 10 4b 04       	movss  xmm1,DWORD PTR [rbx+0x4]
   18082ff8e:	f3 0f 10 03          	movss  xmm0,DWORD PTR [rbx]
   18082ff92:	f3 0f 5c 50 08       	subss  xmm2,DWORD PTR [rax+0x8]
   18082ff97:	f3 0f 5c 48 04       	subss  xmm1,DWORD PTR [rax+0x4]
   18082ff9c:	f3 0f 5c 00          	subss  xmm0,DWORD PTR [rax]
   18082ffa0:	f3 0f 11 54 24 68    	movss  DWORD PTR [rsp+0x68],xmm2
   18082ffa6:	f3 0f 11 4c 24 64    	movss  DWORD PTR [rsp+0x64],xmm1
   18082ffac:	f3 0f 11 44 24 60    	movss  DWORD PTR [rsp+0x60],xmm0
   18082ffb2:	e8 39 c8 4e 01       	call   0x181d1c7f0
   18082ffb7:	f3 41 0f 11 86 ac 17 	movss  DWORD PTR [r14+0x17ac],xmm0
   18082ffbe:	00 00 
   18082ffc0:	33 d2                	xor    edx,edx
   18082ffc2:	49 8b 9e f8 0e 00 00 	mov    rbx,QWORD PTR [r14+0xef8]
   18082ffc9:	48 8b cb             	mov    rcx,rbx
   18082ffcc:	e8 df b2 e1 ff       	call   0x18064b2b0
   18082ffd1:	85 c0                	test   eax,eax
   18082ffd3:	79 05                	jns    0x18082ffda
   18082ffd5:	49 8b dd             	mov    rbx,r13
   18082ffd8:	eb 0f                	jmp    0x18082ffe9
   18082ffda:	48 63 c8             	movsxd rcx,eax
   18082ffdd:	48 8b 43 70          	mov    rax,QWORD PTR [rbx+0x70]
   18082ffe1:	48 c1 e1 05          	shl    rcx,0x5
   18082ffe5:	48 8b 1c 01          	mov    rbx,QWORD PTR [rcx+rax*1]
   18082ffe9:	49 8b 8e 68 18 00 00 	mov    rcx,QWORD PTR [r14+0x1868]
   18082fff0:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18082fff3:	ff 90 48 06 00 00    	call   QWORD PTR [rax+0x648]
   18082fff9:	48 85 c0             	test   rax,rax
   18082fffc:	0f 85 9d 00 00 00    	jne    0x18083009f
   180830002:	4c 8d 05 67 89 19 02 	lea    r8,[rip+0x2198967]        # 0x1829c8970
   180830009:	48 8d 55 38          	lea    rdx,[rbp+0x38]
   18083000d:	48 8d 4b 2c          	lea    rcx,[rbx+0x2c]
   180830011:	e8 aa 39 a2 ff       	call   0x1802539c0
   180830016:	44 38 28             	cmp    BYTE PTR [rax],r13b
   180830019:	7e 78                	jle    0x180830093
   18083001b:	8b 4b 08             	mov    ecx,DWORD PTR [rbx+0x8]
   18083001e:	83 f9 ff             	cmp    ecx,0xffffffff
   180830021:	74 4a                	je     0x18083006d
   180830023:	4c 8b 05 26 bf 19 03 	mov    r8,QWORD PTR [rip+0x319bf26]        # 0x1839cbf50
   18083002a:	4d 85 c0             	test   r8,r8
   18083002d:	74 3e                	je     0x18083006d
   18083002f:	83 f9 fe             	cmp    ecx,0xfffffffe
   180830032:	74 2e                	je     0x180830062
   180830034:	8b c1                	mov    eax,ecx
   180830036:	25 ff 7f 00 00       	and    eax,0x7fff
   18083003b:	8b d0                	mov    edx,eax
   18083003d:	48 c1 e8 09          	shr    rax,0x9
   180830041:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   180830045:	4d 85 c9             	test   r9,r9
   180830048:	74 18                	je     0x180830062
   18083004a:	81 e2 ff 01 00 00    	and    edx,0x1ff
   180830050:	48 6b c2 70          	imul   rax,rdx,0x70
   180830054:	49 03 c1             	add    rax,r9
   180830057:	74 09                	je     0x180830062
   180830059:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   18083005c:	49 0f 45 c5          	cmovne rax,r13
   180830060:	eb 03                	jmp    0x180830065
   180830062:	49 8b c5             	mov    rax,r13
   180830065:	48 85 c0             	test   rax,rax
   180830068:	74 03                	je     0x18083006d
   18083006a:	4c 8b 28             	mov    r13,QWORD PTR [rax]
   18083006d:	49 8b 55 10          	mov    rdx,QWORD PTR [r13+0x10]
   180830071:	48 8d 4d 48          	lea    rcx,[rbp+0x48]
   180830075:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180830078:	e8 a3 e2 1d 00       	call   0x180a0e320
   18083007d:	4c 8d 45 48          	lea    r8,[rbp+0x48]
   180830081:	48 8d 55 40          	lea    rdx,[rbp+0x40]
   180830085:	48 8d 4b 2c          	lea    rcx,[rbx+0x2c]
   180830089:	e8 32 39 a2 ff       	call   0x1802539c0
   18083008e:	80 38 ff             	cmp    BYTE PTR [rax],0xff
   180830091:	74 0c                	je     0x18083009f
   180830093:	49 8b ce             	mov    rcx,r14
   180830096:	e8 a5 40 fb ff       	call   0x1807e4140
   18083009b:	84 c0                	test   al,al
   18083009d:	74 1e                	je     0x1808300bd
   18083009f:	48 b8 00 00 00 00 00 	movabs rax,0x1000000000000
   1808300a6:	00 01 00 
   1808300a9:	49 09 86 38 17 00 00 	or     QWORD PTR [r14+0x1738],rax
   1808300b0:	f3 0f 10 05 b8 88 19 	movss  xmm0,DWORD PTR [rip+0x21988b8]        # 0x1829c8970
   1808300b7:	02 
   1808300b8:	f3 0f 11 43 2c       	movss  DWORD PTR [rbx+0x2c],xmm0
   1808300bd:	48 8b bc 24 00 01 00 	mov    rdi,QWORD PTR [rsp+0x100]
   1808300c4:	00 
   1808300c5:	48 8b 9c 24 10 01 00 	mov    rbx,QWORD PTR [rsp+0x110]
   1808300cc:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001808300cd <.text+0x82f0cd>:
   1808300cd:	4c 8b bc 24 f0 00 00 	mov    r15,QWORD PTR [rsp+0xf0]
   1808300d4:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001808300d5 <.text+0x82f0d5>:
   1808300d5:	4c 8b ac 24 f8 00 00 	mov    r13,QWORD PTR [rsp+0xf8]
   1808300dc:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001808300dd <.text+0x82f0dd>:
   1808300dd:	0f 28 b4 24 e0 00 00 	movaps xmm6,XMMWORD PTR [rsp+0xe0]
   1808300e4:	00 
   1808300e5:	0f 28 bc 24 d0 00 00 	movaps xmm7,XMMWORD PTR [rsp+0xd0]
   1808300ec:	00 
   1808300ed:	44 0f 28 84 24 c0 00 	movaps xmm8,XMMWORD PTR [rsp+0xc0]
   1808300f4:	00 00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001808300f6 <.text+0x82f0f6>:
   1808300f6:	48 81 c4 18 01 00 00 	add    rsp,0x118
   1808300fd:	41 5e                	pop    r14
   1808300ff:	5d                   	pop    rbp
   180830100:	c3                   	ret
