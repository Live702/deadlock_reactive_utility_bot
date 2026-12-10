
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018060ffa0 <.text+0x60efa0>:
   18060ffa0:	48 89 5c 24 10       	mov    QWORD PTR [rsp+0x10],rbx
   18060ffa5:	57                   	push   rdi
   18060ffa6:	48 83 ec 50          	sub    rsp,0x50
   18060ffaa:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18060ffad:	48 8b d9             	mov    rbx,rcx
   18060ffb0:	0f 29 74 24 40       	movaps XMMWORD PTR [rsp+0x40],xmm6
   18060ffb5:	0f 28 f1             	movaps xmm6,xmm1
   18060ffb8:	ff 90 78 0f 00 00    	call   QWORD PTR [rax+0xf78]
   18060ffbe:	48 8b cb             	mov    rcx,rbx
   18060ffc1:	0f b6 f8             	movzx  edi,al
   18060ffc4:	e8 a7 b8 82 00       	call   0x180e3b870
   18060ffc9:	83 f8 01             	cmp    eax,0x1
   18060ffcc:	76 09                	jbe    0x18060ffd7
   18060ffce:	40 84 ff             	test   dil,dil
   18060ffd1:	0f 84 11 01 00 00    	je     0x1806100e8
   18060ffd7:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   18060ffda:	48 8b cb             	mov    rcx,rbx
   18060ffdd:	ff 90 28 0f 00 00    	call   QWORD PTR [rax+0xf28]
   18060ffe3:	84 c0                	test   al,al
   18060ffe5:	0f 85 fd 00 00 00    	jne    0x1806100e8
   18060ffeb:	f6 05 e6 ef 5e 03 01 	test   BYTE PTR [rip+0x35eefe6],0x1        # 0x183bfefd8
   18060fff2:	0f 85 f0 00 00 00    	jne    0x1806100e8
   18060fff8:	c7 05 16 eb 5e 03 00 	mov    DWORD PTR [rip+0x35eeb16],0x0        # 0x183bfeb18
   18060ffff:	00 00 00 
   180610002:	0f 31                	rdtsc
   180610004:	48 c1 e2 20          	shl    rdx,0x20
   180610008:	48 8d 4c 24 60       	lea    rcx,[rsp+0x60]
   18061000d:	48 0b c2             	or     rax,rdx
   180610010:	48 89 05 f9 ea 5e 03 	mov    QWORD PTR [rip+0x35eeaf9],rax        # 0x183bfeb10
   180610017:	e8 a4 74 7a 01       	call   0x181db74c0
   18061001c:	48 8b cb             	mov    rcx,rbx
   18061001f:	e8 6c bf ff ff       	call   0x18060bf90
   180610024:	48 8b 8b f8 0e 00 00 	mov    rcx,QWORD PTR [rbx+0xef8]
   18061002b:	e8 10 fd 03 00       	call   0x18064fd40
   180610030:	48 85 c0             	test   rax,rax
   180610033:	74 10                	je     0x180610045
   180610035:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   180610038:	48 8b c8             	mov    rcx,rax
   18061003b:	ff 12                	call   QWORD PTR [rdx]
   18061003d:	84 c0                	test   al,al
   18061003f:	0f 85 82 00 00 00    	jne    0x1806100c7
   180610045:	48 8b 05 54 70 24 03 	mov    rax,QWORD PTR [rip+0x3247054]        # 0x1838570a0
   18061004c:	48 8b cb             	mov    rcx,rbx
   18061004f:	48 8b bb d0 0e 00 00 	mov    rdi,QWORD PTR [rbx+0xed0]
   180610056:	f3 0f 10 40 54       	movss  xmm0,DWORD PTR [rax+0x54]
   18061005b:	f3 0f 5e f0          	divss  xmm6,xmm0
   18061005f:	f3 0f 58 35 79 b5 3e 	addss  xmm6,DWORD PTR [rip+0x23eb579]        # 0x1829fb5e0
   180610066:	02 
   180610067:	f3 0f 2c c6          	cvttss2si eax,xmm6
   18061006b:	66 0f 6e f0          	movd   xmm6,eax
   18061006f:	0f 5b f6             	cvtdq2ps xmm6,xmm6
   180610072:	f3 0f 59 f0          	mulss  xmm6,xmm0
   180610076:	e8 a5 b6 5b 01       	call   0x181bcb720
   18061007b:	48 8b 88 a0 04 00 00 	mov    rcx,QWORD PTR [rax+0x4a0]
   180610082:	48 85 c9             	test   rcx,rcx
   180610085:	74 15                	je     0x18061009c
   180610087:	0f 10 81 70 03 00 00 	movups xmm0,XMMWORD PTR [rcx+0x370]
   18061008e:	0f 29 44 24 20       	movaps XMMWORD PTR [rsp+0x20],xmm0
   180610093:	0f 10 89 80 03 00 00 	movups xmm1,XMMWORD PTR [rcx+0x380]
   18061009a:	eb 13                	jmp    0x1806100af
   18061009c:	0f 28 05 ad 7e ee 03 	movaps xmm0,XMMWORD PTR [rip+0x3ee7ead]        # 0x1844f7f50
   1806100a3:	0f 28 0d b6 7e ee 03 	movaps xmm1,XMMWORD PTR [rip+0x3ee7eb6]        # 0x1844f7f60
   1806100aa:	0f 29 44 24 20       	movaps XMMWORD PTR [rsp+0x20],xmm0
   1806100af:	45 33 c9             	xor    r9d,r9d
   1806100b2:	0f 29 4c 24 30       	movaps XMMWORD PTR [rsp+0x30],xmm1
   1806100b7:	0f 28 d6             	movaps xmm2,xmm6
   1806100ba:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   1806100bf:	48 8b cf             	mov    rcx,rdi
   1806100c2:	e8 29 52 08 00       	call   0x1806952f0
   1806100c7:	0f 31                	rdtsc
   1806100c9:	48 c1 e2 20          	shl    rdx,0x20
   1806100cd:	48 8d 4c 24 60       	lea    rcx,[rsp+0x60]
   1806100d2:	48 0b c2             	or     rax,rdx
   1806100d5:	48 2b 05 34 ea 5e 03 	sub    rax,QWORD PTR [rip+0x35eea34]        # 0x183bfeb10
   1806100dc:	48 89 05 2d ea 5e 03 	mov    QWORD PTR [rip+0x35eea2d],rax        # 0x183bfeb10
   1806100e3:	e8 f8 77 7a 01       	call   0x181db78e0
   1806100e8:	48 8b 5c 24 68       	mov    rbx,QWORD PTR [rsp+0x68]
   1806100ed:	0f 28 74 24 40       	movaps xmm6,XMMWORD PTR [rsp+0x40]
   1806100f2:	48 83 c4 50          	add    rsp,0x50
   1806100f6:	5f                   	pop    rdi
   1806100f7:	c3                   	ret
