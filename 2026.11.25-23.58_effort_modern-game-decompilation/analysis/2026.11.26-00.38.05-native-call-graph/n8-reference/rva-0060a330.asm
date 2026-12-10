
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018060a330 <.text+0x609330>:
   18060a330:	48 89 5c 24 18       	mov    QWORD PTR [rsp+0x18],rbx
   18060a335:	56                   	push   rsi
   18060a336:	57                   	push   rdi
   18060a337:	41 54                	push   r12
   18060a339:	41 55                	push   r13
   18060a33b:	41 57                	push   r15
   18060a33d:	48 83 ec 20          	sub    rsp,0x20
   18060a341:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18060a344:	45 0f b7 e8          	movzx  r13d,r8w
   18060a348:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
   18060a34b:	4c 8b e2             	mov    r12,rdx
   18060a34e:	4c 8b f9             	mov    r15,rcx
   18060a351:	ff 90 60 0c 00 00    	call   QWORD PTR [rax+0xc60]
   18060a357:	33 f6                	xor    esi,esi
   18060a359:	4c 8b d0             	mov    r10,rax
   18060a35c:	8b fe                	mov    edi,esi
   18060a35e:	48 85 db             	test   rbx,rbx
   18060a361:	74 03                	je     0x18060a366
   18060a363:	8b 7b fc             	mov    edi,DWORD PTR [rbx-0x4]
   18060a366:	39 70 10             	cmp    DWORD PTR [rax+0x10],esi
   18060a369:	0f 84 c4 00 00 00    	je     0x18060a433
   18060a36f:	f7 40 04 ff ff ff 7f 	test   DWORD PTR [rax+0x4],0x7fffffff

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018060a376 <.text+0x609376>:
   18060a376:	48 89 6c 24 50       	mov    QWORD PTR [rsp+0x50],rbp
   18060a37b:	4c 89 74 24 58       	mov    QWORD PTR [rsp+0x58],r14
   18060a380:	4c 8b f6             	mov    r14,rsi
   18060a383:	74 04                	je     0x18060a389
   18060a385:	4c 8b 70 08          	mov    r14,QWORD PTR [rax+0x8]
   18060a389:	44 8b 58 14          	mov    r11d,DWORD PTR [rax+0x14]
   18060a38d:	41 ff cb             	dec    r11d
   18060a390:	41 8b eb             	mov    ebp,r11d
   18060a393:	23 ef                	and    ebp,edi
   18060a395:	8b d5                	mov    edx,ebp
   18060a397:	48 8d 0c 6d 00 00 00 	lea    rcx,[rbp*2+0x0]
   18060a39e:	00 
   18060a39f:	48 03 cd             	add    rcx,rbp
   18060a3a2:	41 8b 04 ce          	mov    eax,DWORD PTR [r14+rcx*8]
   18060a3a6:	8b c8                	mov    ecx,eax
   18060a3a8:	41 23 cb             	and    ecx,r11d
   18060a3ab:	c1 f8 1f             	sar    eax,0x1f
   18060a3ae:	0b c8                	or     ecx,eax
   18060a3b0:	3b cd                	cmp    ecx,ebp
   18060a3b2:	75 75                	jne    0x18060a429
   18060a3b4:	0f 1f 40 00          	nop    DWORD PTR [rax+0x0]
   18060a3b8:	0f 1f 84 00 00 00 00 	nop    DWORD PTR [rax+rax*1+0x0]
   18060a3bf:	00 
   18060a3c0:	8b c2                	mov    eax,edx
   18060a3c2:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   18060a3c6:	45 8b 04 ce          	mov    r8d,DWORD PTR [r14+rcx*8]
   18060a3ca:	4d 8d 0c ce          	lea    r9,[r14+rcx*8]
   18060a3ce:	41 8b c8             	mov    ecx,r8d
   18060a3d1:	41 8b c0             	mov    eax,r8d
   18060a3d4:	41 23 cb             	and    ecx,r11d
   18060a3d7:	c1 f8 1f             	sar    eax,0x1f
   18060a3da:	0b c8                	or     ecx,eax
   18060a3dc:	3b cd                	cmp    ecx,ebp
   18060a3de:	75 19                	jne    0x18060a3f9
   18060a3e0:	41 8b c0             	mov    eax,r8d
   18060a3e3:	33 c7                	xor    eax,edi
   18060a3e5:	a9 ff ff ff 3f       	test   eax,0x3fffffff
   18060a3ea:	75 06                	jne    0x18060a3f2
   18060a3ec:	49 39 59 08          	cmp    QWORD PTR [r9+0x8],rbx
   18060a3f0:	74 0e                	je     0x18060a400
   18060a3f2:	41 0f ba e0 1e       	bt     r8d,0x1e
   18060a3f7:	72 30                	jb     0x18060a429
   18060a3f9:	ff c2                	inc    edx
   18060a3fb:	41 23 d3             	and    edx,r11d
   18060a3fe:	eb c0                	jmp    0x18060a3c0
   18060a400:	83 fa ff             	cmp    edx,0xffffffff
   18060a403:	74 24                	je     0x18060a429
   18060a405:	41 f7 42 04 ff ff ff 	test   DWORD PTR [r10+0x4],0x7fffffff
   18060a40c:	7f 
   18060a40d:	74 04                	je     0x18060a413
   18060a40f:	49 8b 72 08          	mov    rsi,QWORD PTR [r10+0x8]
   18060a413:	48 63 c2             	movsxd rax,edx
   18060a416:	45 0f b7 c5          	movzx  r8d,r13w
   18060a41a:	49 8b d4             	mov    rdx,r12
   18060a41d:	49 8b cf             	mov    rcx,r15
   18060a420:	4c 8d 0c 40          	lea    r9,[rax+rax*2]
   18060a424:	42 ff 54 ce 10       	call   QWORD PTR [rsi+r9*8+0x10]
   18060a429:	48 8b 6c 24 50       	mov    rbp,QWORD PTR [rsp+0x50]
   18060a42e:	4c 8b 74 24 58       	mov    r14,QWORD PTR [rsp+0x58]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018060a433 <.text+0x609433>:
   18060a433:	48 8b 5c 24 60       	mov    rbx,QWORD PTR [rsp+0x60]
   18060a438:	48 83 c4 20          	add    rsp,0x20
   18060a43c:	41 5f                	pop    r15
   18060a43e:	41 5d                	pop    r13
   18060a440:	41 5c                	pop    r12
   18060a442:	5f                   	pop    rdi
   18060a443:	5e                   	pop    rsi
   18060a444:	c3                   	ret
