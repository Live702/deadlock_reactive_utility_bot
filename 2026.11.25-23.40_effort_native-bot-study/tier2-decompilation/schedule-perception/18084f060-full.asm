
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018084f060 <.text+0x84e060>:
   18084f060:	40 53                	rex push rbx
   18084f062:	56                   	push   rsi
   18084f063:	48 83 ec 78          	sub    rsp,0x78
   18084f067:	48 8b d9             	mov    rbx,rcx
   18084f06a:	0f b6 f2             	movzx  esi,dl
   18084f06d:	48 8b 49 18          	mov    rcx,QWORD PTR [rcx+0x18]
   18084f071:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18084f074:	ff 90 30 05 00 00    	call   QWORD PTR [rax+0x530]
   18084f07a:	84 c0                	test   al,al
   18084f07c:	0f 84 c3 01 00 00    	je     0x18084f245
   18084f082:	48 8b 0d 7f 17 ad 03 	mov    rcx,QWORD PTR [rip+0x3ad177f]        # 0x184320808
   18084f089:	e8 f2 84 1d 00       	call   0x180a27580
   18084f08e:	84 c0                	test   al,al
   18084f090:	0f 84 af 01 00 00    	je     0x18084f245
   18084f096:	48 8b 43 18          	mov    rax,QWORD PTR [rbx+0x18]
   18084f09a:	0f b6 88 48 03 00 00 	movzx  ecx,BYTE PTR [rax+0x348]
   18084f0a1:	80 f9 02             	cmp    cl,0x2
   18084f0a4:	0f 82 9b 01 00 00    	jb     0x18084f245
   18084f0aa:	80 f9 03             	cmp    cl,0x3
   18084f0ad:	0f 87 92 01 00 00    	ja     0x18084f245
   18084f0b3:	48 8b 0d 4e 17 ad 03 	mov    rcx,QWORD PTR [rip+0x3ad174e]        # 0x184320808

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018084f0ba <.text+0x84e0ba>:
   18084f0ba:	48 89 7c 24 70       	mov    QWORD PTR [rsp+0x70],rdi
   18084f0bf:	0f 29 74 24 60       	movaps XMMWORD PTR [rsp+0x60],xmm6
   18084f0c4:	e8 b7 0c 1c 00       	call   0x180a0fd80
   18084f0c9:	48 8b 0d c0 93 46 03 	mov    rcx,QWORD PTR [rip+0x34693c0]        # 0x183cb8490
   18084f0d0:	8b f8                	mov    edi,eax
   18084f0d2:	0f 57 f6             	xorps  xmm6,xmm6
   18084f0d5:	80 79 58 00          	cmp    BYTE PTR [rcx+0x58],0x0
   18084f0d9:	74 67                	je     0x18084f142
   18084f0db:	48 8b 8b 98 4b 00 00 	mov    rcx,QWORD PTR [rbx+0x4b98]
   18084f0e2:	f3 0f 10 49 04       	movss  xmm1,DWORD PTR [rcx+0x4]
   18084f0e7:	0f 2f ce             	comiss xmm1,xmm6
   18084f0ea:	76 56                	jbe    0x18084f142
   18084f0ec:	3b 83 f0 4a 00 00    	cmp    eax,DWORD PTR [rbx+0x4af0]
   18084f0f2:	7e 4e                	jle    0x18084f142
   18084f0f4:	ff c8                	dec    eax
   18084f0f6:	33 d2                	xor    edx,edx
   18084f0f8:	41 b9 07 00 00 00    	mov    r9d,0x7
   18084f0fe:	66 0f 6e c0          	movd   xmm0,eax
   18084f102:	33 c0                	xor    eax,eax
   18084f104:	48 89 44 24 40       	mov    QWORD PTR [rsp+0x40],rax
   18084f109:	48 89 44 24 38       	mov    QWORD PTR [rsp+0x38],rax
   18084f10e:	0f 5b c0             	cvtdq2ps xmm0,xmm0
   18084f111:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   18084f115:	c7 44 24 28 01 00 00 	mov    DWORD PTR [rsp+0x28],0x1
   18084f11c:	00 
   18084f11d:	c7 44 24 20 01 00 00 	mov    DWORD PTR [rsp+0x20],0x1
   18084f124:	00 
   18084f125:	f3 0f 59 41 08       	mulss  xmm0,DWORD PTR [rcx+0x8]
   18084f12a:	48 8b 4b 18          	mov    rcx,QWORD PTR [rbx+0x18]
   18084f12e:	f3 0f 58 c1          	addss  xmm0,xmm1
   18084f132:	f3 44 0f 2c c0       	cvttss2si r8d,xmm0
   18084f137:	e8 44 5e fb ff       	call   0x180804f80
   18084f13c:	89 bb f0 4a 00 00    	mov    DWORD PTR [rbx+0x4af0],edi
   18084f142:	83 bb 90 49 00 00 00 	cmp    DWORD PTR [rbx+0x4990],0x0
   18084f149:	75 08                	jne    0x18084f153
   18084f14b:	48 8b cb             	mov    rcx,rbx
   18084f14e:	e8 5d 42 ff ff       	call   0x1808433b0
   18084f153:	0f 29 7c 24 50       	movaps XMMWORD PTR [rsp+0x50],xmm7
   18084f158:	40 84 f6             	test   sil,sil
   18084f15b:	75 66                	jne    0x18084f1c3
   18084f15d:	48 8b 83 98 4b 00 00 	mov    rax,QWORD PTR [rbx+0x4b98]
   18084f164:	f3 0f 10 78 3c       	movss  xmm7,DWORD PTR [rax+0x3c]
   18084f169:	0f 2f fe             	comiss xmm7,xmm6
   18084f16c:	0f 86 c4 00 00 00    	jbe    0x18084f236
   18084f172:	48 8b 43 18          	mov    rax,QWORD PTR [rbx+0x18]
   18084f176:	48 8d 8c 24 a0 00 00 	lea    rcx,[rsp+0xa0]
   18084f17d:	00 
   18084f17e:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
   18084f182:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18084f185:	e8 96 f1 1b 00       	call   0x180a0e320
   18084f18a:	48 8d bb 8c 49 00 00 	lea    rdi,[rbx+0x498c]
   18084f191:	0f 28 d7             	movaps xmm2,xmm7
   18084f194:	48 8b d7             	mov    rdx,rdi
   18084f197:	48 8d 8c 24 a8 00 00 	lea    rcx,[rsp+0xa8]
   18084f19e:	00 
   18084f19f:	e8 dc 2e a0 ff       	call   0x180252080
   18084f1a4:	4c 8b c0             	mov    r8,rax
   18084f1a7:	48 8d 94 24 90 00 00 	lea    rdx,[rsp+0x90]
   18084f1ae:	00 
   18084f1af:	48 8d 8c 24 a0 00 00 	lea    rcx,[rsp+0xa0]
   18084f1b6:	00 
   18084f1b7:	e8 04 48 a0 ff       	call   0x1802539c0
   18084f1bc:	40 38 30             	cmp    BYTE PTR [rax],sil
   18084f1bf:	7e 75                	jle    0x18084f236
   18084f1c1:	eb 07                	jmp    0x18084f1ca
   18084f1c3:	48 8d bb 8c 49 00 00 	lea    rdi,[rbx+0x498c]
   18084f1ca:	48 8b 83 98 4b 00 00 	mov    rax,QWORD PTR [rbx+0x4b98]
   18084f1d1:	48 8b cb             	mov    rcx,rbx
   18084f1d4:	80 78 44 00          	cmp    BYTE PTR [rax+0x44],0x0
   18084f1d8:	74 07                	je     0x18084f1e1
   18084f1da:	e8 e1 1f ff ff       	call   0x1808411c0
   18084f1df:	eb 05                	jmp    0x18084f1e6
   18084f1e1:	e8 ca 41 ff ff       	call   0x1808433b0
   18084f1e6:	48 8b 83 98 4b 00 00 	mov    rax,QWORD PTR [rbx+0x4b98]
   18084f1ed:	0f 57 c0             	xorps  xmm0,xmm0
   18084f1f0:	f3 0f 10 48 3c       	movss  xmm1,DWORD PTR [rax+0x3c]
   18084f1f5:	ff 15 35 40 15 02    	call   QWORD PTR [rip+0x2154035]        # 0x1829a3230
   18084f1fb:	48 8b 43 18          	mov    rax,QWORD PTR [rbx+0x18]
   18084f1ff:	48 8d 8c 24 90 00 00 	lea    rcx,[rsp+0x90]
   18084f206:	00 
   18084f207:	0f 28 f0             	movaps xmm6,xmm0
   18084f20a:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
   18084f20e:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18084f211:	e8 0a f1 1b 00       	call   0x180a0e320
   18084f216:	0f 28 d6             	movaps xmm2,xmm6
   18084f219:	48 8d 94 24 90 00 00 	lea    rdx,[rsp+0x90]
   18084f220:	00 
   18084f221:	48 8d 8c 24 a0 00 00 	lea    rcx,[rsp+0xa0]
   18084f228:	00 
   18084f229:	e8 52 2e a0 ff       	call   0x180252080
   18084f22e:	f3 0f 10 00          	movss  xmm0,DWORD PTR [rax]
   18084f232:	f3 0f 11 07          	movss  DWORD PTR [rdi],xmm0
   18084f236:	0f 28 7c 24 50       	movaps xmm7,XMMWORD PTR [rsp+0x50]
   18084f23b:	48 8b 7c 24 70       	mov    rdi,QWORD PTR [rsp+0x70]
   18084f240:	0f 28 74 24 60       	movaps xmm6,XMMWORD PTR [rsp+0x60]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018084f245 <.text+0x84e245>:
   18084f245:	48 83 c4 78          	add    rsp,0x78
   18084f249:	5e                   	pop    rsi
   18084f24a:	5b                   	pop    rbx
   18084f24b:	c3                   	ret
