
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807ffdb0 <.text+0x7fedb0>:
   1807ffdb0:	40 53                	rex push rbx
   1807ffdb2:	57                   	push   rdi
   1807ffdb3:	48 83 ec 48          	sub    rsp,0x48
   1807ffdb7:	0f 57 c0             	xorps  xmm0,xmm0
   1807ffdba:	48 8b fa             	mov    rdi,rdx
   1807ffdbd:	0f 2f 81 10 17 00 00 	comiss xmm0,DWORD PTR [rcx+0x1710]
   1807ffdc4:	48 8b d9             	mov    rbx,rcx
   1807ffdc7:	0f 86 df 00 00 00    	jbe    0x1807ffeac
   1807ffdcd:	48 8b 89 68 18 00 00 	mov    rcx,QWORD PTR [rcx+0x1868]
   1807ffdd4:	e8 77 ea a6 ff       	call   0x18026e850
   1807ffdd9:	48 85 c0             	test   rax,rax
   1807ffddc:	0f 84 ca 00 00 00    	je     0x1807ffeac
   1807ffde2:	8b 0d 18 be da 03    	mov    ecx,DWORD PTR [rip+0x3dabe18]        # 0x1845abc00

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807ffde8 <.text+0x7fede8>:
   1807ffde8:	48 89 6c 24 70       	mov    QWORD PTR [rsp+0x70],rbp
   1807ffded:	48 89 74 24 78       	mov    QWORD PTR [rsp+0x78],rsi
   1807ffdf2:	48 8d b0 c8 04 00 00 	lea    rsi,[rax+0x4c8]
   1807ffdf9:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   1807ffdfc:	4c 89 64 24 40       	mov    QWORD PTR [rsp+0x40],r12
   1807ffe01:	4c 89 74 24 38       	mov    QWORD PTR [rsp+0x38],r14
   1807ffe06:	4c 89 7c 24 30       	mov    QWORD PTR [rsp+0x30],r15
   1807ffe0b:	4c 8b 38             	mov    r15,QWORD PTR [rax]
   1807ffe0e:	65 48 8b 04 25 58 00 	mov    rax,QWORD PTR gs:0x58
   1807ffe15:	00 00 
   1807ffe17:	41 bc 48 4b 00 00    	mov    r12d,0x4b48
   1807ffe1d:	0f 29 74 24 20       	movaps XMMWORD PTR [rsp+0x20],xmm6
   1807ffe22:	48 8b 2c c8          	mov    rbp,QWORD PTR [rax+rcx*8]
   1807ffe26:	8b 0d 54 c1 1c 03    	mov    ecx,DWORD PTR [rip+0x31cc154]        # 0x1839cbf80
   1807ffe2c:	41 3b 0c 2c          	cmp    ecx,DWORD PTR [r12+rbp*1]
   1807ffe30:	0f 8f ca 00 00 00    	jg     0x1807fff00
   1807ffe36:	48 8b 05 3b c1 1c 03 	mov    rax,QWORD PTR [rip+0x31cc13b]        # 0x1839cbf78
   1807ffe3d:	41 3b 0c 2c          	cmp    ecx,DWORD PTR [r12+rbp*1]
   1807ffe41:	4c 8b 64 24 40       	mov    r12,QWORD PTR [rsp+0x40]
   1807ffe46:	48 8b 6c 24 70       	mov    rbp,QWORD PTR [rsp+0x70]
   1807ffe4b:	48 89 44 24 68       	mov    QWORD PTR [rsp+0x68],rax
   1807ffe50:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   1807ffe53:	4c 8b 30             	mov    r14,QWORD PTR [rax]
   1807ffe56:	0f 8f ea 00 00 00    	jg     0x1807fff46

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807ffe5c <.text+0x7fee5c>:
   1807ffe5c:	48 8b 05 15 c1 1c 03 	mov    rax,QWORD PTR [rip+0x31cc115]        # 0x1839cbf78
   1807ffe63:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   1807ffe68:	48 8b ce             	mov    rcx,rsi
   1807ffe6b:	48 89 44 24 60       	mov    QWORD PTR [rsp+0x60],rax
   1807ffe70:	41 ff d6             	call   r14
   1807ffe73:	48 8d 54 24 68       	lea    rdx,[rsp+0x68]
   1807ffe78:	48 8b ce             	mov    rcx,rsi
   1807ffe7b:	f3 0f 10 70 5c       	movss  xmm6,DWORD PTR [rax+0x5c]
   1807ffe80:	41 ff d7             	call   r15
   1807ffe83:	4c 8b 7c 24 30       	mov    r15,QWORD PTR [rsp+0x30]
   1807ffe88:	4c 8b 74 24 38       	mov    r14,QWORD PTR [rsp+0x38]
   1807ffe8d:	48 8b 74 24 78       	mov    rsi,QWORD PTR [rsp+0x78]
   1807ffe92:	f3 0f 58 70 58       	addss  xmm6,DWORD PTR [rax+0x58]
   1807ffe97:	f3 0f 59 35 91 74 1d 	mulss  xmm6,DWORD PTR [rip+0x21d7491]        # 0x1829d7330
   1807ffe9e:	02 
   1807ffe9f:	f3 0f 11 b3 10 17 00 	movss  DWORD PTR [rbx+0x1710],xmm6
   1807ffea6:	00 
   1807ffea7:	0f 28 74 24 20       	movaps xmm6,XMMWORD PTR [rsp+0x20]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807ffeac <.text+0x7feeac>:
   1807ffeac:	48 85 ff             	test   rdi,rdi
   1807ffeaf:	74 33                	je     0x1807ffee4
   1807ffeb1:	48 8b 47 10          	mov    rax,QWORD PTR [rdi+0x10]
   1807ffeb5:	48 85 c0             	test   rax,rax
   1807ffeb8:	74 2a                	je     0x1807ffee4
   1807ffeba:	44 8b 40 10          	mov    r8d,DWORD PTR [rax+0x10]
   1807ffebe:	b9 ff 7f 00 00       	mov    ecx,0x7fff
   1807ffec3:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
   1807ffec6:	41 8b d0             	mov    edx,r8d
   1807ffec9:	83 e0 01             	and    eax,0x1
   1807ffecc:	c1 ea 0f             	shr    edx,0xf
   1807ffecf:	2b d0                	sub    edx,eax
   1807ffed1:	41 8b c0             	mov    eax,r8d
   1807ffed4:	23 c1                	and    eax,ecx
   1807ffed6:	c1 e2 0f             	shl    edx,0xf
   1807ffed9:	41 83 f8 ff          	cmp    r8d,0xffffffff
   1807ffedd:	0f 45 c8             	cmovne ecx,eax
   1807ffee0:	0b d1                	or     edx,ecx
   1807ffee2:	eb 05                	jmp    0x1807ffee9
   1807ffee4:	ba ff ff ff ff       	mov    edx,0xffffffff
   1807ffee9:	48 8b 8b 70 18 00 00 	mov    rcx,QWORD PTR [rbx+0x1870]
   1807ffef0:	e8 3b f5 ff ff       	call   0x1807ff430
   1807ffef5:	f3 0f 2c c0          	cvttss2si eax,xmm0
   1807ffef9:	48 83 c4 48          	add    rsp,0x48
   1807ffefd:	5f                   	pop    rdi
   1807ffefe:	5b                   	pop    rbx
   1807ffeff:	c3                   	ret

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807fff00 <.text+0x7fef00>:
   1807fff00:	48 8d 0d 79 c0 1c 03 	lea    rcx,[rip+0x31cc079]        # 0x1839cbf80
   1807fff07:	e8 b0 d3 0c 02       	call   0x1828cd2bc
   1807fff0c:	8b 0d 6e c0 1c 03    	mov    ecx,DWORD PTR [rip+0x31cc06e]        # 0x1839cbf80
   1807fff12:	83 f9 ff             	cmp    ecx,0xffffffff
   1807fff15:	0f 85 1b ff ff ff    	jne    0x1807ffe36
   1807fff1b:	48 8d 0d 2e a3 1c 02 	lea    rcx,[rip+0x21ca32e]        # 0x1829ca250
   1807fff22:	ff 15 b8 33 1a 02    	call   QWORD PTR [rip+0x21a33b8]        # 0x1829a32e0
   1807fff28:	48 8d 0d 51 c0 1c 03 	lea    rcx,[rip+0x31cc051]        # 0x1839cbf80
   1807fff2f:	48 89 05 42 c0 1c 03 	mov    QWORD PTR [rip+0x31cc042],rax        # 0x1839cbf78
   1807fff36:	e8 15 d3 0c 02       	call   0x1828cd250
   1807fff3b:	8b 0d 3f c0 1c 03    	mov    ecx,DWORD PTR [rip+0x31cc03f]        # 0x1839cbf80
   1807fff41:	e9 f0 fe ff ff       	jmp    0x1807ffe36

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807fff46 <.text+0x7fef46>:
   1807fff46:	48 8d 0d 33 c0 1c 03 	lea    rcx,[rip+0x31cc033]        # 0x1839cbf80
   1807fff4d:	e8 6a d3 0c 02       	call   0x1828cd2bc
   1807fff52:	83 3d 27 c0 1c 03 ff 	cmp    DWORD PTR [rip+0x31cc027],0xffffffff        # 0x1839cbf80
   1807fff59:	0f 85 fd fe ff ff    	jne    0x1807ffe5c
   1807fff5f:	48 8d 0d ea a2 1c 02 	lea    rcx,[rip+0x21ca2ea]        # 0x1829ca250
   1807fff66:	ff 15 74 33 1a 02    	call   QWORD PTR [rip+0x21a3374]        # 0x1829a32e0
   1807fff6c:	48 8d 0d 0d c0 1c 03 	lea    rcx,[rip+0x31cc00d]        # 0x1839cbf80
   1807fff73:	48 89 05 fe bf 1c 03 	mov    QWORD PTR [rip+0x31cbffe],rax        # 0x1839cbf78
   1807fff7a:	e8 d1 d2 0c 02       	call   0x1828cd250
   1807fff7f:	e9 d8 fe ff ff       	jmp    0x1807ffe5c
