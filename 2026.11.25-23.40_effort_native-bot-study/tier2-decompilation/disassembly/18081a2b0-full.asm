
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018081a2b0 <.text+0x8192b0>:
   18081a2b0:	40 53                	rex push rbx
   18081a2b2:	48 83 ec 20          	sub    rsp,0x20
   18081a2b6:	48 8b 05 7b 82 44 03 	mov    rax,QWORD PTR [rip+0x344827b]        # 0x183c62538
   18081a2bd:	48 8b d9             	mov    rbx,rcx
   18081a2c0:	83 78 58 00          	cmp    DWORD PTR [rax+0x58],0x0
   18081a2c4:	0f 8f a3 01 00 00    	jg     0x18081a46d
   18081a2ca:	80 b9 a0 4b 00 00 00 	cmp    BYTE PTR [rcx+0x4ba0],0x0
   18081a2d1:	0f 85 96 01 00 00    	jne    0x18081a46d
   18081a2d7:	48 8b 05 2a 84 44 03 	mov    rax,QWORD PTR [rip+0x344842a]        # 0x183c62708

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018081a2de <.text+0x8192de>:
   18081a2de:	48 89 7c 24 30       	mov    QWORD PTR [rsp+0x30],rdi
   18081a2e3:	8b 78 58             	mov    edi,DWORD PTR [rax+0x58]
   18081a2e6:	85 ff                	test   edi,edi
   18081a2e8:	0f 88 72 01 00 00    	js     0x18081a460
   18081a2ee:	48 8b 49 18          	mov    rcx,QWORD PTR [rcx+0x18]
   18081a2f2:	48 8d 54 24 38       	lea    rdx,[rsp+0x38]
   18081a2f7:	e8 84 22 cc 01       	call   0x1824dc580
   18081a2fc:	3b 7c 24 38          	cmp    edi,DWORD PTR [rsp+0x38]
   18081a300:	0f 84 5a 01 00 00    	je     0x18081a460
   18081a306:	48 8b 05 33 f9 50 03 	mov    rax,QWORD PTR [rip+0x350f933]        # 0x183d29c40
   18081a30d:	8b 78 58             	mov    edi,DWORD PTR [rax+0x58]
   18081a310:	85 ff                	test   edi,edi
   18081a312:	0f 88 48 01 00 00    	js     0x18081a460
   18081a318:	48 8b 4b 18          	mov    rcx,QWORD PTR [rbx+0x18]
   18081a31c:	48 8d 54 24 38       	lea    rdx,[rsp+0x38]
   18081a321:	e8 5a 22 cc 01       	call   0x1824dc580
   18081a326:	3b 7c 24 38          	cmp    edi,DWORD PTR [rsp+0x38]
   18081a32a:	0f 84 30 01 00 00    	je     0x18081a460
   18081a330:	48 8b 05 c1 82 44 03 	mov    rax,QWORD PTR [rip+0x34482c1]        # 0x183c625f8
   18081a337:	8b 78 58             	mov    edi,DWORD PTR [rax+0x58]
   18081a33a:	85 ff                	test   edi,edi
   18081a33c:	0f 88 1e 01 00 00    	js     0x18081a460
   18081a342:	48 8b 4b 18          	mov    rcx,QWORD PTR [rbx+0x18]
   18081a346:	48 8d 54 24 38       	lea    rdx,[rsp+0x38]
   18081a34b:	e8 30 22 cc 01       	call   0x1824dc580
   18081a350:	3b 7c 24 38          	cmp    edi,DWORD PTR [rsp+0x38]
   18081a354:	0f 84 06 01 00 00    	je     0x18081a460
   18081a35a:	8b 83 c0 4a 00 00    	mov    eax,DWORD PTR [rbx+0x4ac0]
   18081a360:	83 f8 ff             	cmp    eax,0xffffffff
   18081a363:	74 0c                	je     0x18081a371
   18081a365:	3b 83 a8 4a 00 00    	cmp    eax,DWORD PTR [rbx+0x4aa8]
   18081a36b:	0f 8c ef 00 00 00    	jl     0x18081a460
   18081a371:	48 8b 05 00 82 44 03 	mov    rax,QWORD PTR [rip+0x3448200]        # 0x183c62578
   18081a378:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   18081a37c:	0f 85 de 00 00 00    	jne    0x18081a460
   18081a382:	48 8b 05 3f 82 44 03 	mov    rax,QWORD PTR [rip+0x344823f]        # 0x183c625c8
   18081a389:	83 78 58 00          	cmp    DWORD PTR [rax+0x58],0x0
   18081a38d:	0f 85 cd 00 00 00    	jne    0x18081a460
   18081a393:	48 8b 05 3e 82 44 03 	mov    rax,QWORD PTR [rip+0x344823e]        # 0x183c625d8
   18081a39a:	83 78 58 00          	cmp    DWORD PTR [rax+0x58],0x0
   18081a39e:	0f 85 bc 00 00 00    	jne    0x18081a460
   18081a3a4:	48 8b 05 3d 82 44 03 	mov    rax,QWORD PTR [rip+0x344823d]        # 0x183c625e8
   18081a3ab:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   18081a3af:	0f 85 ab 00 00 00    	jne    0x18081a460
   18081a3b5:	48 8b 05 ec 81 44 03 	mov    rax,QWORD PTR [rip+0x34481ec]        # 0x183c625a8
   18081a3bc:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   18081a3c0:	0f 85 9a 00 00 00    	jne    0x18081a460
   18081a3c6:	48 8b 05 bb 81 44 03 	mov    rax,QWORD PTR [rip+0x34481bb]        # 0x183c62588
   18081a3cd:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   18081a3d1:	0f 85 89 00 00 00    	jne    0x18081a460
   18081a3d7:	48 8b 05 ba 81 44 03 	mov    rax,QWORD PTR [rip+0x34481ba]        # 0x183c62598
   18081a3de:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   18081a3e2:	75 7c                	jne    0x18081a460
   18081a3e4:	48 8b 05 cd 81 44 03 	mov    rax,QWORD PTR [rip+0x34481cd]        # 0x183c625b8
   18081a3eb:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   18081a3ef:	75 6f                	jne    0x18081a460
   18081a3f1:	48 8d 8b 40 49 00 00 	lea    rcx,[rbx+0x4940]
   18081a3f8:	e8 a3 13 b9 ff       	call   0x1803ab7a0
   18081a3fd:	84 c0                	test   al,al
   18081a3ff:	75 5f                	jne    0x18081a460
   18081a401:	33 d2                	xor    edx,edx
   18081a403:	48 8d 8b 40 49 00 00 	lea    rcx,[rbx+0x4940]
   18081a40a:	e8 f1 cb fb ff       	call   0x1807d7000
   18081a40f:	84 c0                	test   al,al
   18081a411:	74 10                	je     0x18081a423
   18081a413:	48 8d 8b 48 49 00 00 	lea    rcx,[rbx+0x4948]
   18081a41a:	e8 11 14 fd ff       	call   0x1807eb830
   18081a41f:	85 c0                	test   eax,eax
   18081a421:	7f 3d                	jg     0x18081a460
   18081a423:	48 8b 0d de 63 b0 03 	mov    rcx,QWORD PTR [rip+0x3b063de]        # 0x184320808
   18081a42a:	e8 51 d1 20 00       	call   0x180a27580
   18081a42f:	84 c0                	test   al,al
   18081a431:	75 20                	jne    0x18081a453
   18081a433:	48 8b 0d ce 63 b0 03 	mov    rcx,QWORD PTR [rip+0x3b063ce]        # 0x184320808
   18081a43a:	e8 81 d1 20 00       	call   0x180a275c0
   18081a43f:	84 c0                	test   al,al
   18081a441:	75 10                	jne    0x18081a453
   18081a443:	48 8b 0d be 63 b0 03 	mov    rcx,QWORD PTR [rip+0x3b063be]        # 0x184320808
   18081a44a:	e8 11 d1 20 00       	call   0x180a27560
   18081a44f:	84 c0                	test   al,al
   18081a451:	74 0d                	je     0x18081a460
   18081a453:	48 8b 7c 24 30       	mov    rdi,QWORD PTR [rsp+0x30]
   18081a458:	32 c0                	xor    al,al
   18081a45a:	48 83 c4 20          	add    rsp,0x20
   18081a45e:	5b                   	pop    rbx
   18081a45f:	c3                   	ret

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018081a460 <.text+0x819460>:
   18081a460:	48 8b 7c 24 30       	mov    rdi,QWORD PTR [rsp+0x30]
   18081a465:	b0 01                	mov    al,0x1
   18081a467:	48 83 c4 20          	add    rsp,0x20
   18081a46b:	5b                   	pop    rbx
   18081a46c:	c3                   	ret

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018081a46d <.text+0x81946d>:
   18081a46d:	32 c0                	xor    al,al
   18081a46f:	48 83 c4 20          	add    rsp,0x20
   18081a473:	5b                   	pop    rbx
   18081a474:	c3                   	ret
