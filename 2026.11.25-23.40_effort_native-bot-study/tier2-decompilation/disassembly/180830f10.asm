
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180830f10 <.text+0x82ff10>:
   180830f10:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   180830f15:	48 89 74 24 18       	mov    QWORD PTR [rsp+0x18],rsi
   180830f1a:	57                   	push   rdi
   180830f1b:	48 83 ec 50          	sub    rsp,0x50
   180830f1f:	48 8b 05 4a 19 43 03 	mov    rax,QWORD PTR [rip+0x343194a]        # 0x183c62870
   180830f26:	48 8b f9             	mov    rdi,rcx
   180830f29:	0f 29 74 24 40       	movaps XMMWORD PTR [rsp+0x40],xmm6
   180830f2e:	0f 29 7c 24 30       	movaps XMMWORD PTR [rsp+0x30],xmm7
   180830f33:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   180830f37:	0f 85 58 02 00 00    	jne    0x180831195
   180830f3d:	48 8b 89 68 18 00 00 	mov    rcx,QWORD PTR [rcx+0x1868]
   180830f44:	48 85 c9             	test   rcx,rcx
   180830f47:	74 12                	je     0x180830f5b
   180830f49:	ba 0e 00 00 00       	mov    edx,0xe
   180830f4e:	e8 9d f3 5e 00       	call   0x180e202f0
   180830f53:	84 c0                	test   al,al
   180830f55:	0f 85 3a 02 00 00    	jne    0x180831195
   180830f5b:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   180830f62:	e8 e9 d8 a3 ff       	call   0x18026e850
   180830f67:	48 85 c0             	test   rax,rax
   180830f6a:	0f 84 25 02 00 00    	je     0x180831195
   180830f70:	80 b8 24 16 00 00 00 	cmp    BYTE PTR [rax+0x1624],0x0
   180830f77:	0f 85 18 02 00 00    	jne    0x180831195
   180830f7d:	66 0f 6e b8 f8 15 00 	movd   xmm7,DWORD PTR [rax+0x15f8]
   180830f84:	00 
   180830f85:	48 8b c8             	mov    rcx,rax
   180830f88:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   180830f8b:	0f 5b ff             	cvtdq2ps xmm7,xmm7
   180830f8e:	ff 92 c8 0b 00 00    	call   QWORD PTR [rdx+0xbc8]
   180830f94:	f3 0f 10 0d 68 63 1a 	movss  xmm1,DWORD PTR [rip+0x21a6368]        # 0x1829d7304
   180830f9b:	02 
   180830f9c:	66 0f 6e c0          	movd   xmm0,eax
   180830fa0:	0f 5b c0             	cvtdq2ps xmm0,xmm0
   180830fa3:	f3 0f 5e f8          	divss  xmm7,xmm0
   180830fa7:	0f 2f cf             	comiss xmm1,xmm7
   180830faa:	76 12                	jbe    0x180830fbe
   180830fac:	48 81 8f 38 17 00 00 	or     QWORD PTR [rdi+0x1738],0x2000
   180830fb3:	00 20 00 00 
   180830fb7:	b0 01                	mov    al,0x1
   180830fb9:	e9 d9 01 00 00       	jmp    0x180831197
   180830fbe:	48 8b cf             	mov    rcx,rdi
   180830fc1:	e8 0a ee db ff       	call   0x1805efdd0
   180830fc6:	48 85 c0             	test   rax,rax
   180830fc9:	75 0d                	jne    0x180830fd8
   180830fcb:	f3 0f 10 05 81 63 1a 	movss  xmm0,DWORD PTR [rip+0x21a6381]        # 0x1829d7354
   180830fd2:	02 
   180830fd3:	0f 2f c7             	comiss xmm0,xmm7
   180830fd6:	77 d4                	ja     0x180830fac
   180830fd8:	48 8b cf             	mov    rcx,rdi
   180830fdb:	e8 f0 ed db ff       	call   0x1805efdd0
   180830fe0:	be ff 7f 00 00       	mov    esi,0x7fff
   180830fe5:	48 85 c0             	test   rax,rax
   180830fe8:	0f 84 42 01 00 00    	je     0x180831130
   180830fee:	48 8b 87 20 03 00 00 	mov    rax,QWORD PTR [rdi+0x320]
   180830ff5:	f3 0f 10 80 98 0c 00 	movss  xmm0,DWORD PTR [rax+0xc98]
   180830ffc:	00 
   180830ffd:	0f 2f c7             	comiss xmm0,xmm7
   180831000:	76 69                	jbe    0x18083106b
   180831002:	48 8b cf             	mov    rcx,rdi
   180831005:	e8 86 bb 5e 00       	call   0x180e1cb90
   18083100a:	48 8b cf             	mov    rcx,rdi
   18083100d:	48 8b d8             	mov    rbx,rax
   180831010:	e8 bb ed db ff       	call   0x1805efdd0
   180831015:	48 8b c8             	mov    rcx,rax
   180831018:	e8 73 bb 5e 00       	call   0x180e1cb90
   18083101d:	f3 0f 10 03          	movss  xmm0,DWORD PTR [rbx]
   180831021:	48 8d 4c 24 68       	lea    rcx,[rsp+0x68]
   180831026:	f3 0f 10 53 04       	movss  xmm2,DWORD PTR [rbx+0x4]
   18083102b:	f2 0f 10 18          	movsd  xmm3,QWORD PTR [rax]
   18083102f:	48 8b 87 20 03 00 00 	mov    rax,QWORD PTR [rdi+0x320]
   180831036:	f3 0f 5c c3          	subss  xmm0,xmm3
   18083103a:	0f 28 cb             	movaps xmm1,xmm3
   18083103d:	0f c6 c9 55          	shufps xmm1,xmm1,0x55
   180831041:	f3 0f 5c d1          	subss  xmm2,xmm1
   180831045:	f3 0f 10 b0 94 0c 00 	movss  xmm6,DWORD PTR [rax+0xc94]
   18083104c:	00 
   18083104d:	f3 0f 11 44 24 68    	movss  DWORD PTR [rsp+0x68],xmm0
   180831053:	f3 0f 11 54 24 6c    	movss  DWORD PTR [rsp+0x6c],xmm2
   180831059:	e8 92 65 a6 ff       	call   0x1802975f0
   18083105e:	f3 0f 59 f6          	mulss  xmm6,xmm6
   180831062:	0f 2f c6             	comiss xmm0,xmm6
   180831065:	0f 87 41 ff ff ff    	ja     0x180830fac
   18083106b:	48 8b cf             	mov    rcx,rdi
   18083106e:	e8 ed 34 50 00       	call   0x180d34560
   180831073:	4c 8b c0             	mov    r8,rax
   180831076:	8b 50 48             	mov    edx,DWORD PTR [rax+0x48]
   180831079:	83 fa ff             	cmp    edx,0xffffffff
   18083107c:	74 53                	je     0x1808310d1
   18083107e:	4c 8b 0d cb ae 19 03 	mov    r9,QWORD PTR [rip+0x319aecb]        # 0x1839cbf50
   180831085:	4d 85 c9             	test   r9,r9
   180831088:	74 47                	je     0x1808310d1
   18083108a:	83 fa fe             	cmp    edx,0xfffffffe
   18083108d:	74 2e                	je     0x1808310bd
   18083108f:	8b ca                	mov    ecx,edx
   180831091:	23 ce                	and    ecx,esi
   180831093:	8b c1                	mov    eax,ecx
   180831095:	48 c1 e8 09          	shr    rax,0x9
   180831099:	4d 8b 14 c1          	mov    r10,QWORD PTR [r9+rax*8]
   18083109d:	4d 85 d2             	test   r10,r10
   1808310a0:	74 1b                	je     0x1808310bd
   1808310a2:	8b c1                	mov    eax,ecx
   1808310a4:	25 ff 01 00 00       	and    eax,0x1ff
   1808310a9:	48 6b c8 70          	imul   rcx,rax,0x70
   1808310ad:	49 03 ca             	add    rcx,r10
   1808310b0:	74 0b                	je     0x1808310bd
   1808310b2:	33 c0                	xor    eax,eax
   1808310b4:	39 51 10             	cmp    DWORD PTR [rcx+0x10],edx
   1808310b7:	48 0f 45 c8          	cmovne rcx,rax
   1808310bb:	eb 04                	jmp    0x1808310c1
   1808310bd:	33 c0                	xor    eax,eax
   1808310bf:	8b c8                	mov    ecx,eax
   1808310c1:	48 85 c9             	test   rcx,rcx
   1808310c4:	74 0b                	je     0x1808310d1
   1808310c6:	48 83 39 00          	cmp    QWORD PTR [rcx],0x0
   1808310ca:	74 05                	je     0x1808310d1
   1808310cc:	0f 57 d2             	xorps  xmm2,xmm2
   1808310cf:	eb 3e                	jmp    0x18083110f
   1808310d1:	f3 41 0f 10 40 4c    	movss  xmm0,DWORD PTR [r8+0x4c]
   1808310d7:	49 8d 58 4c          	lea    rbx,[r8+0x4c]
   1808310db:	f3 0f 10 15 15 63 1a 	movss  xmm2,DWORD PTR [rip+0x21a6315]        # 0x1829d73f8
   1808310e2:	02 
   1808310e3:	0f 2e c2             	ucomiss xmm0,xmm2
   1808310e6:	7a 02                	jp     0x1808310ea
   1808310e8:	74 25                	je     0x18083110f
   1808310ea:	49 8b 40 38          	mov    rax,QWORD PTR [r8+0x38]
   1808310ee:	48 8d 4c 24 68       	lea    rcx,[rsp+0x68]
   1808310f3:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
   1808310f7:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   1808310fa:	e8 21 d2 1d 00       	call   0x180a0e320
   1808310ff:	48 8b d3             	mov    rdx,rbx
   180831102:	48 8d 4c 24 68       	lea    rcx,[rsp+0x68]
   180831107:	e8 64 0f a2 ff       	call   0x180252070
   18083110c:	0f 28 d0             	movaps xmm2,xmm0
   18083110f:	48 8b 87 20 03 00 00 	mov    rax,QWORD PTR [rdi+0x320]
   180831116:	f3 0f 10 88 9c 0c 00 	movss  xmm1,DWORD PTR [rax+0xc9c]
   18083111d:	00 
   18083111e:	0f 2f cf             	comiss xmm1,xmm7
   180831121:	76 0d                	jbe    0x180831130
   180831123:	0f 2f 90 a0 0c 00 00 	comiss xmm2,DWORD PTR [rax+0xca0]
   18083112a:	0f 87 7c fe ff ff    	ja     0x180830fac
   180831130:	48 8b 87 20 03 00 00 	mov    rax,QWORD PTR [rdi+0x320]
   180831137:	48 8b cf             	mov    rcx,rdi
   18083113a:	48 8b 9f 70 18 00 00 	mov    rbx,QWORD PTR [rdi+0x1870]
   180831141:	f3 0f 10 b0 a4 0c 00 	movss  xmm6,DWORD PTR [rax+0xca4]
   180831148:	00 
   180831149:	e8 82 ec db ff       	call   0x1805efdd0
   18083114e:	48 85 c0             	test   rax,rax
   180831151:	74 2a                	je     0x18083117d
   180831153:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
   180831157:	48 85 c0             	test   rax,rax
   18083115a:	74 21                	je     0x18083117d
   18083115c:	8b 48 10             	mov    ecx,DWORD PTR [rax+0x10]
   18083115f:	8b d1                	mov    edx,ecx
   180831161:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
   180831164:	83 e0 01             	and    eax,0x1
   180831167:	c1 ea 0f             	shr    edx,0xf
   18083116a:	2b d0                	sub    edx,eax
   18083116c:	8b c1                	mov    eax,ecx
   18083116e:	23 c6                	and    eax,esi
   180831170:	c1 e2 0f             	shl    edx,0xf
   180831173:	83 f9 ff             	cmp    ecx,0xffffffff
   180831176:	0f 45 f0             	cmovne esi,eax
   180831179:	0b d6                	or     edx,esi
   18083117b:	eb 05                	jmp    0x180831182
   18083117d:	ba ff ff ff ff       	mov    edx,0xffffffff
   180831182:	0f 28 d6             	movaps xmm2,xmm6
   180831185:	48 8b cb             	mov    rcx,rbx
   180831188:	e8 33 dc fa ff       	call   0x1807dedc0
   18083118d:	84 c0                	test   al,al
   18083118f:	0f 85 17 fe ff ff    	jne    0x180830fac
   180831195:	32 c0                	xor    al,al
   180831197:	48 8b 5c 24 60       	mov    rbx,QWORD PTR [rsp+0x60]
   18083119c:	48 8b 74 24 70       	mov    rsi,QWORD PTR [rsp+0x70]
   1808311a1:	0f 28 74 24 40       	movaps xmm6,XMMWORD PTR [rsp+0x40]
   1808311a6:	0f 28 7c 24 30       	movaps xmm7,XMMWORD PTR [rsp+0x30]
   1808311ab:	48 83 c4 50          	add    rsp,0x50
   1808311af:	5f                   	pop    rdi
   1808311b0:	c3                   	ret
