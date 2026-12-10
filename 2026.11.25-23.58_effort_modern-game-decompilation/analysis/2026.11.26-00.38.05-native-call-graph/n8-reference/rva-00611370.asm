
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180611370 <.text+0x610370>:
   180611370:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   180611375:	48 89 74 24 10       	mov    QWORD PTR [rsp+0x10],rsi
   18061137a:	57                   	push   rdi
   18061137b:	48 83 ec 50          	sub    rsp,0x50
   18061137f:	33 f6                	xor    esi,esi
   180611381:	48 8b d9             	mov    rbx,rcx
   180611384:	89 35 1e 95 5b 03    	mov    DWORD PTR [rip+0x35b951e],esi        # 0x183bca8a8
   18061138a:	0f 31                	rdtsc
   18061138c:	48 c1 e2 20          	shl    rdx,0x20
   180611390:	48 0b c2             	or     rax,rdx
   180611393:	48 89 05 06 95 5b 03 	mov    QWORD PTR [rip+0x35b9506],rax        # 0x183bca8a0
   18061139a:	0f b6 b9 32 0d 00 00 	movzx  edi,BYTE PTR [rcx+0xd32]
   1806113a1:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806113a4:	40 88 b9 31 0d 00 00 	mov    BYTE PTR [rcx+0xd31],dil
   1806113ab:	40 88 b1 32 0d 00 00 	mov    BYTE PTR [rcx+0xd32],sil
   1806113b2:	40 88 b1 48 0d 00 00 	mov    BYTE PTR [rcx+0xd48],sil
   1806113b9:	ff 90 58 0f 00 00    	call   QWORD PTR [rax+0xf58]
   1806113bf:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1806113c2:	48 8b cb             	mov    rcx,rbx
   1806113c5:	ff 90 d0 0b 00 00    	call   QWORD PTR [rax+0xbd0]
   1806113cb:	84 c0                	test   al,al
   1806113cd:	75 5d                	jne    0x18061142c
   1806113cf:	0f 57 c0             	xorps  xmm0,xmm0
   1806113d2:	4c 8d 44 24 28       	lea    r8,[rsp+0x28]
   1806113d7:	b8 ff ff 00 00       	mov    eax,0xffff
   1806113dc:	40 0f b6 d7          	movzx  edx,dil
   1806113e0:	48 8b cb             	mov    rcx,rbx
   1806113e3:	66 89 44 24 48       	mov    WORD PTR [rsp+0x48],ax
   1806113e8:	0f 11 44 24 28       	movups XMMWORD PTR [rsp+0x28],xmm0
   1806113ed:	0f 11 44 24 38       	movups XMMWORD PTR [rsp+0x38],xmm0
   1806113f2:	e8 99 d3 fc ff       	call   0x1805de790
   1806113f7:	40 38 b3 31 0d 00 00 	cmp    BYTE PTR [rbx+0xd31],sil
   1806113fe:	75 0d                	jne    0x18061140d
   180611400:	48 8d 54 24 28       	lea    rdx,[rsp+0x28]
   180611405:	48 8b cb             	mov    rcx,rbx
   180611408:	e8 23 84 ff ff       	call   0x180609830
   18061140d:	48 8b 8b d0 0e 00 00 	mov    rcx,QWORD PTR [rbx+0xed0]
   180611414:	33 d2                	xor    edx,edx
   180611416:	e8 45 41 08 00       	call   0x180695560
   18061141b:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   18061141e:	48 8d 54 24 28       	lea    rdx,[rsp+0x28]
   180611423:	48 8b cb             	mov    rcx,rbx
   180611426:	ff 90 b8 0c 00 00    	call   QWORD PTR [rax+0xcb8]
   18061142c:	40 38 b3 31 0d 00 00 	cmp    BYTE PTR [rbx+0xd31],sil
   180611433:	75 07                	jne    0x18061143c
   180611435:	c6 83 31 0d 00 00 01 	mov    BYTE PTR [rbx+0xd31],0x1
   18061143c:	89 35 96 94 5b 03    	mov    DWORD PTR [rip+0x35b9496],esi        # 0x183bca8d8
   180611442:	0f 31                	rdtsc
   180611444:	48 c1 e2 20          	shl    rdx,0x20
   180611448:	48 8b cb             	mov    rcx,rbx
   18061144b:	48 0b c2             	or     rax,rdx
   18061144e:	40 88 35 8b da 5b 03 	mov    BYTE PTR [rip+0x35bda8b],sil        # 0x183bceee0
   180611455:	48 89 05 74 94 5b 03 	mov    QWORD PTR [rip+0x35b9474],rax        # 0x183bca8d0
   18061145c:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   18061145f:	ff 90 90 0b 00 00    	call   QWORD PTR [rax+0xb90]
   180611465:	0f 31                	rdtsc
   180611467:	48 c1 e2 20          	shl    rdx,0x20
   18061146b:	48 8b cb             	mov    rcx,rbx
   18061146e:	48 0b c2             	or     rax,rdx
   180611471:	48 2b 05 58 94 5b 03 	sub    rax,QWORD PTR [rip+0x35b9458]        # 0x183bca8d0
   180611478:	48 89 05 51 94 5b 03 	mov    QWORD PTR [rip+0x35b9451],rax        # 0x183bca8d0
   18061147f:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180611482:	ff 90 d0 0b 00 00    	call   QWORD PTR [rax+0xbd0]
   180611488:	84 c0                	test   al,al
   18061148a:	75 0c                	jne    0x180611498
   18061148c:	48 8d 8b 08 0e 00 00 	lea    rcx,[rbx+0xe08]
   180611493:	e8 08 21 0e 00       	call   0x1806f35a0
   180611498:	48 8b cb             	mov    rcx,rbx
   18061149b:	e8 c0 48 ff ff       	call   0x180605d60
   1806114a0:	f6 05 a9 98 5b 03 02 	test   BYTE PTR [rip+0x35b98a9],0x2        # 0x183bcad50
   1806114a7:	74 7d                	je     0x180611526
   1806114a9:	48 8b 83 d0 0e 00 00 	mov    rax,QWORD PTR [rbx+0xed0]
   1806114b0:	b2 01                	mov    dl,0x1
   1806114b2:	48 85 c0             	test   rax,rax
   1806114b5:	48 8d 48 48          	lea    rcx,[rax+0x48]
   1806114b9:	48 0f 44 ce          	cmove  rcx,rsi
   1806114bd:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806114c0:	ff 50 20             	call   QWORD PTR [rax+0x20]
   1806114c3:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   1806114c8:	48 8b c8             	mov    rcx,rax
   1806114cb:	4c 8b 00             	mov    r8,QWORD PTR [rax]
   1806114ce:	41 ff 50 28          	call   QWORD PTR [r8+0x28]
   1806114d2:	48 39 74 24 20       	cmp    QWORD PTR [rsp+0x20],rsi
   1806114d7:	74 4d                	je     0x180611526
   1806114d9:	48 8b 83 d0 0e 00 00 	mov    rax,QWORD PTR [rbx+0xed0]
   1806114e0:	b2 01                	mov    dl,0x1
   1806114e2:	48 85 c0             	test   rax,rax
   1806114e5:	48 8d 48 48          	lea    rcx,[rax+0x48]
   1806114e9:	48 0f 44 ce          	cmove  rcx,rsi
   1806114ed:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806114f0:	ff 50 20             	call   QWORD PTR [rax+0x20]
   1806114f3:	48 8b c8             	mov    rcx,rax
   1806114f6:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   1806114f9:	ff 52 48             	call   QWORD PTR [rdx+0x48]
   1806114fc:	83 f8 02             	cmp    eax,0x2
   1806114ff:	75 25                	jne    0x180611526
   180611501:	8b 05 c9 d6 0d 03    	mov    eax,DWORD PTR [rip+0x30dd6c9]        # 0x1836eebd0
   180611507:	39 83 20 11 00 00    	cmp    DWORD PTR [rbx+0x1120],eax
   18061150d:	7c 17                	jl     0x180611526
   18061150f:	48 8b cb             	mov    rcx,rbx
   180611512:	e8 e9 6d 59 01       	call   0x181ba8300
   180611517:	0f 57 c9             	xorps  xmm1,xmm1
   18061151a:	48 8b c8             	mov    rcx,rax
   18061151d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   180611520:	ff 92 00 01 00 00    	call   QWORD PTR [rdx+0x100]
   180611526:	0f 31                	rdtsc
   180611528:	48 8b 5c 24 60       	mov    rbx,QWORD PTR [rsp+0x60]
   18061152d:	48 8b 74 24 68       	mov    rsi,QWORD PTR [rsp+0x68]
   180611532:	48 c1 e2 20          	shl    rdx,0x20
   180611536:	48 0b c2             	or     rax,rdx
   180611539:	48 2b 05 60 93 5b 03 	sub    rax,QWORD PTR [rip+0x35b9360]        # 0x183bca8a0
   180611540:	48 89 05 59 93 5b 03 	mov    QWORD PTR [rip+0x35b9359],rax        # 0x183bca8a0
   180611547:	48 83 c4 50          	add    rsp,0x50
   18061154b:	5f                   	pop    rdi
   18061154c:	c3                   	ret
