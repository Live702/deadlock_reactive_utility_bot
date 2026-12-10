
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001808311c0 <.text+0x8301c0>:
   1808311c0:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   1808311c5:	57                   	push   rdi
   1808311c6:	48 83 ec 60          	sub    rsp,0x60
   1808311ca:	48 8b 05 bf 16 43 03 	mov    rax,QWORD PTR [rip+0x34316bf]        # 0x183c62890
   1808311d1:	48 8b f9             	mov    rdi,rcx
   1808311d4:	0f 29 74 24 50       	movaps XMMWORD PTR [rsp+0x50],xmm6
   1808311d9:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   1808311dd:	0f 85 74 01 00 00    	jne    0x180831357
   1808311e3:	e8 78 31 fb ff       	call   0x1807e4360
   1808311e8:	84 c0                	test   al,al
   1808311ea:	0f 84 67 01 00 00    	je     0x180831357
   1808311f0:	8b 8f 7c 18 00 00    	mov    ecx,DWORD PTR [rdi+0x187c]
   1808311f6:	33 db                	xor    ebx,ebx
   1808311f8:	83 f9 ff             	cmp    ecx,0xffffffff
   1808311fb:	74 4c                	je     0x180831249
   1808311fd:	4c 8b 05 4c ad 19 03 	mov    r8,QWORD PTR [rip+0x319ad4c]        # 0x1839cbf50
   180831204:	4d 85 c0             	test   r8,r8
   180831207:	74 40                	je     0x180831249
   180831209:	83 f9 fe             	cmp    ecx,0xfffffffe
   18083120c:	74 2e                	je     0x18083123c
   18083120e:	8b c1                	mov    eax,ecx
   180831210:	25 ff 7f 00 00       	and    eax,0x7fff
   180831215:	8b d0                	mov    edx,eax
   180831217:	48 c1 e8 09          	shr    rax,0x9
   18083121b:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   18083121f:	4d 85 c9             	test   r9,r9
   180831222:	74 18                	je     0x18083123c
   180831224:	81 e2 ff 01 00 00    	and    edx,0x1ff
   18083122a:	48 6b c2 70          	imul   rax,rdx,0x70
   18083122e:	49 03 c1             	add    rax,r9
   180831231:	74 09                	je     0x18083123c
   180831233:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   180831236:	48 0f 45 c3          	cmovne rax,rbx
   18083123a:	eb 03                	jmp    0x18083123f
   18083123c:	48 8b c3             	mov    rax,rbx
   18083123f:	48 85 c0             	test   rax,rax
   180831242:	74 05                	je     0x180831249
   180831244:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180831247:	eb 03                	jmp    0x18083124c
   180831249:	48 8b cb             	mov    rcx,rbx
   18083124c:	48 8d 54 24 30       	lea    rdx,[rsp+0x30]
   180831251:	e8 ba 83 a3 ff       	call   0x180269610
   180831256:	8b 8f 7c 18 00 00    	mov    ecx,DWORD PTR [rdi+0x187c]
   18083125c:	f3 0f 10 74 24 30    	movss  xmm6,DWORD PTR [rsp+0x30]
   180831262:	83 f9 ff             	cmp    ecx,0xffffffff
   180831265:	74 4c                	je     0x1808312b3
   180831267:	4c 8b 05 e2 ac 19 03 	mov    r8,QWORD PTR [rip+0x319ace2]        # 0x1839cbf50
   18083126e:	4d 85 c0             	test   r8,r8
   180831271:	74 40                	je     0x1808312b3
   180831273:	83 f9 fe             	cmp    ecx,0xfffffffe
   180831276:	74 2e                	je     0x1808312a6
   180831278:	8b c1                	mov    eax,ecx
   18083127a:	25 ff 7f 00 00       	and    eax,0x7fff
   18083127f:	8b d0                	mov    edx,eax
   180831281:	48 c1 e8 09          	shr    rax,0x9
   180831285:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   180831289:	4d 85 c9             	test   r9,r9
   18083128c:	74 18                	je     0x1808312a6
   18083128e:	81 e2 ff 01 00 00    	and    edx,0x1ff
   180831294:	48 6b c2 70          	imul   rax,rdx,0x70
   180831298:	49 03 c1             	add    rax,r9
   18083129b:	74 09                	je     0x1808312a6
   18083129d:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   1808312a0:	48 0f 45 c3          	cmovne rax,rbx
   1808312a4:	eb 03                	jmp    0x1808312a9
   1808312a6:	48 8b c3             	mov    rax,rbx
   1808312a9:	48 85 c0             	test   rax,rax
   1808312ac:	74 05                	je     0x1808312b3
   1808312ae:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1808312b1:	eb 03                	jmp    0x1808312b6
   1808312b3:	48 8b cb             	mov    rcx,rbx
   1808312b6:	f2 0f 10 44 24 38    	movsd  xmm0,QWORD PTR [rsp+0x38]
   1808312bc:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   1808312c1:	8b 44 24 40          	mov    eax,DWORD PTR [rsp+0x40]
   1808312c5:	f2 0f 11 44 24 20    	movsd  QWORD PTR [rsp+0x20],xmm0
   1808312cb:	89 44 24 28          	mov    DWORD PTR [rsp+0x28],eax
   1808312cf:	e8 4c 6a a8 ff       	call   0x1802b7d20
   1808312d4:	84 c0                	test   al,al
   1808312d6:	75 7f                	jne    0x180831357
   1808312d8:	8b 8f 7c 18 00 00    	mov    ecx,DWORD PTR [rdi+0x187c]
   1808312de:	83 f9 ff             	cmp    ecx,0xffffffff
   1808312e1:	74 4a                	je     0x18083132d
   1808312e3:	4c 8b 05 66 ac 19 03 	mov    r8,QWORD PTR [rip+0x319ac66]        # 0x1839cbf50
   1808312ea:	4d 85 c0             	test   r8,r8
   1808312ed:	74 3e                	je     0x18083132d
   1808312ef:	83 f9 fe             	cmp    ecx,0xfffffffe
   1808312f2:	74 2e                	je     0x180831322
   1808312f4:	8b c1                	mov    eax,ecx
   1808312f6:	25 ff 7f 00 00       	and    eax,0x7fff
   1808312fb:	8b d0                	mov    edx,eax
   1808312fd:	48 c1 e8 09          	shr    rax,0x9
   180831301:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   180831305:	4d 85 c9             	test   r9,r9
   180831308:	74 18                	je     0x180831322
   18083130a:	81 e2 ff 01 00 00    	and    edx,0x1ff
   180831310:	48 6b c2 70          	imul   rax,rdx,0x70
   180831314:	49 03 c1             	add    rax,r9
   180831317:	74 09                	je     0x180831322
   180831319:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   18083131c:	48 0f 45 c3          	cmovne rax,rbx
   180831320:	eb 03                	jmp    0x180831325
   180831322:	48 8b c3             	mov    rax,rbx
   180831325:	48 85 c0             	test   rax,rax
   180831328:	74 03                	je     0x18083132d
   18083132a:	48 8b 18             	mov    rbx,QWORD PTR [rax]
   18083132d:	48 8b 83 20 03 00 00 	mov    rax,QWORD PTR [rbx+0x320]
   180831334:	0f 2f b0 80 10 00 00 	comiss xmm6,DWORD PTR [rax+0x1080]
   18083133b:	72 1a                	jb     0x180831357
   18083133d:	48 83 8f 30 17 00 00 	or     QWORD PTR [rdi+0x1730],0x4
   180831344:	04 
   180831345:	b0 01                	mov    al,0x1
   180831347:	48 8b 5c 24 70       	mov    rbx,QWORD PTR [rsp+0x70]
   18083134c:	0f 28 74 24 50       	movaps xmm6,XMMWORD PTR [rsp+0x50]
   180831351:	48 83 c4 60          	add    rsp,0x60
   180831355:	5f                   	pop    rdi
   180831356:	c3                   	ret
   180831357:	48 8b 5c 24 70       	mov    rbx,QWORD PTR [rsp+0x70]
   18083135c:	32 c0                	xor    al,al
   18083135e:	0f 28 74 24 50       	movaps xmm6,XMMWORD PTR [rsp+0x50]
   180831363:	48 83 c4 60          	add    rsp,0x60
   180831367:	5f                   	pop    rdi
   180831368:	c3                   	ret
