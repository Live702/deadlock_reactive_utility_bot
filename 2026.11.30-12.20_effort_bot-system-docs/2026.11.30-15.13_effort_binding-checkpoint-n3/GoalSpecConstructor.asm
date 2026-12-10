
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018067d0d0 <.text+0x67c0d0>:
   18067d0d0:	4c 8b dc             	mov    r11,rsp
   18067d0d3:	49 89 5b 10          	mov    QWORD PTR [r11+0x10],rbx
   18067d0d7:	49 89 73 18          	mov    QWORD PTR [r11+0x18],rsi
   18067d0db:	57                   	push   rdi
   18067d0dc:	48 83 ec 70          	sub    rsp,0x70
   18067d0e0:	49 c7 43 b0 79 01 00 	mov    QWORD PTR [r11-0x50],0x179
   18067d0e7:	00 
   18067d0e8:	48 8d 05 b1 f6 4b 02 	lea    rax,[rip+0x24bf6b1]        # 0x182b3c7a0
   18067d0ef:	49 89 43 a8          	mov    QWORD PTR [r11-0x58],rax
   18067d0f3:	49 8b f0             	mov    rsi,r8
   18067d0f6:	48 8d 05 f3 c2 4a 02 	lea    rax,[rip+0x24ac2f3]        # 0x182b293f0
   18067d0fd:	0f 29 74 24 60       	movaps XMMWORD PTR [rsp+0x60],xmm6
   18067d102:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   18067d106:	4d 8d 43 c8          	lea    r8,[r11-0x38]
   18067d10a:	0f 10 44 24 20       	movups xmm0,XMMWORD PTR [rsp+0x20]
   18067d10f:	48 8b da             	mov    rbx,rdx
   18067d112:	49 8d 53 08          	lea    rdx,[r11+0x8]
   18067d116:	f2 0f 10 4c 24 30    	movsd  xmm1,QWORD PTR [rsp+0x30]
   18067d11c:	0f 28 f3             	movaps xmm6,xmm3
   18067d11f:	0f 29 44 24 40       	movaps XMMWORD PTR [rsp+0x40],xmm0
   18067d124:	48 8b f9             	mov    rdi,rcx
   18067d127:	49 c7 43 08 00 00 00 	mov    QWORD PTR [r11+0x8],0x0
   18067d12e:	00 
   18067d12f:	f2 0f 11 4c 24 50    	movsd  QWORD PTR [rsp+0x50],xmm1
   18067d135:	e8 86 0a 00 00       	call   0x18067dbc0
   18067d13a:	48 8d 05 87 c2 4a 02 	lea    rax,[rip+0x24ac287]        # 0x182b293c8
   18067d141:	66 c7 87 58 02 00 00 	mov    WORD PTR [rdi+0x258],0x8
   18067d148:	08 00 
   18067d14a:	48 8d 8f 60 02 00 00 	lea    rcx,[rdi+0x260]
   18067d151:	48 89 07             	mov    QWORD PTR [rdi],rax
   18067d154:	e8 47 0f 00 00       	call   0x18067e0a0
   18067d159:	48 c7 87 28 04 00 00 	mov    QWORD PTR [rdi+0x428],0x0
   18067d160:	00 00 00 00 
   18067d164:	48 8b ce             	mov    rcx,rsi
   18067d167:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   18067d16a:	48 89 47 08          	mov    QWORD PTR [rdi+0x8],rax
   18067d16e:	48 8b 84 24 b0 00 00 	mov    rax,QWORD PTR [rsp+0xb0]
   18067d175:	00 
   18067d176:	f3 0f 11 b7 ec 01 00 	movss  DWORD PTR [rdi+0x1ec],xmm6
   18067d17d:	00 
   18067d17e:	0f 10 00             	movups xmm0,XMMWORD PTR [rax]
   18067d181:	f2 0f 10 48 10       	movsd  xmm1,QWORD PTR [rax+0x10]
   18067d186:	8b 84 24 a0 00 00 00 	mov    eax,DWORD PTR [rsp+0xa0]
   18067d18d:	0d 00 c0 02 00       	or     eax,0x2c000
   18067d192:	0f 11 87 88 01 00 00 	movups XMMWORD PTR [rdi+0x188],xmm0
   18067d199:	89 87 70 01 00 00    	mov    DWORD PTR [rdi+0x170],eax
   18067d19f:	f2 0f 11 8f 98 01 00 	movsd  QWORD PTR [rdi+0x198],xmm1
   18067d1a6:	00 
   18067d1a7:	e8 c4 c8 99 01       	call   0x182019a70
   18067d1ac:	84 c0                	test   al,al
   18067d1ae:	74 0b                	je     0x18067d1bb
   18067d1b0:	48 8b d6             	mov    rdx,rsi
   18067d1b3:	48 8b cf             	mov    rcx,rdi
   18067d1b6:	e8 d5 a9 01 00       	call   0x180697b90
   18067d1bb:	4c 8b 8c 24 a8 00 00 	mov    r9,QWORD PTR [rsp+0xa8]
   18067d1c2:	00 
   18067d1c3:	4d 85 c9             	test   r9,r9
   18067d1c6:	0f 84 89 00 00 00    	je     0x18067d255
   18067d1cc:	8b 87 d4 01 00 00    	mov    eax,DWORD PTR [rdi+0x1d4]
   18067d1d2:	41 b8 ff 7f 00 00    	mov    r8d,0x7fff
   18067d1d8:	83 f8 ff             	cmp    eax,0xffffffff
   18067d1db:	74 3b                	je     0x18067d218
   18067d1dd:	4c 8b 15 5c 2f 38 03 	mov    r10,QWORD PTR [rip+0x3382f5c]        # 0x183a00140
   18067d1e4:	4d 85 d2             	test   r10,r10
   18067d1e7:	74 2f                	je     0x18067d218
   18067d1e9:	83 f8 fe             	cmp    eax,0xfffffffe
   18067d1ec:	74 2a                	je     0x18067d218
   18067d1ee:	8b d0                	mov    edx,eax
   18067d1f0:	41 23 d0             	and    edx,r8d
   18067d1f3:	8b ca                	mov    ecx,edx
   18067d1f5:	48 c1 e9 09          	shr    rcx,0x9
   18067d1f9:	4d 8b 1c ca          	mov    r11,QWORD PTR [r10+rcx*8]
   18067d1fd:	4d 85 db             	test   r11,r11
   18067d200:	74 16                	je     0x18067d218
   18067d202:	8b ca                	mov    ecx,edx
   18067d204:	81 e1 ff 01 00 00    	and    ecx,0x1ff
   18067d20a:	48 6b d1 70          	imul   rdx,rcx,0x70
   18067d20e:	49 03 d3             	add    rdx,r11
   18067d211:	74 05                	je     0x18067d218
   18067d213:	39 42 10             	cmp    DWORD PTR [rdx+0x10],eax
   18067d216:	74 3d                	je     0x18067d255
   18067d218:	49 8b 41 10          	mov    rax,QWORD PTR [r9+0x10]
   18067d21c:	48 85 c0             	test   rax,rax
   18067d21f:	74 2a                	je     0x18067d24b
   18067d221:	8b 48 10             	mov    ecx,DWORD PTR [rax+0x10]
   18067d224:	8b d1                	mov    edx,ecx
   18067d226:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
   18067d229:	83 e0 01             	and    eax,0x1
   18067d22c:	c1 ea 0f             	shr    edx,0xf
   18067d22f:	2b d0                	sub    edx,eax
   18067d231:	8b c1                	mov    eax,ecx
   18067d233:	41 23 c0             	and    eax,r8d
   18067d236:	c1 e2 0f             	shl    edx,0xf
   18067d239:	83 f9 ff             	cmp    ecx,0xffffffff
   18067d23c:	44 0f 45 c0          	cmovne r8d,eax
   18067d240:	41 0b d0             	or     edx,r8d
   18067d243:	89 97 e8 01 00 00    	mov    DWORD PTR [rdi+0x1e8],edx
   18067d249:	eb 0a                	jmp    0x18067d255
   18067d24b:	c7 87 e8 01 00 00 ff 	mov    DWORD PTR [rdi+0x1e8],0xffffffff
   18067d252:	ff ff ff 
   18067d255:	0f 28 74 24 60       	movaps xmm6,XMMWORD PTR [rsp+0x60]
   18067d25a:	4c 8d 5c 24 70       	lea    r11,[rsp+0x70]
   18067d25f:	49 8b 5b 18          	mov    rbx,QWORD PTR [r11+0x18]
   18067d263:	48 8b c7             	mov    rax,rdi
   18067d266:	49 8b 73 20          	mov    rsi,QWORD PTR [r11+0x20]
   18067d26a:	49 8b e3             	mov    rsp,r11
   18067d26d:	5f                   	pop    rdi
   18067d26e:	c3                   	ret
