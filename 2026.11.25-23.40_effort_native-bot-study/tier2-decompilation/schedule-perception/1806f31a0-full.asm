
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001806f31a0 <.text+0x6f21a0>:
   1806f31a0:	48 8b c4             	mov    rax,rsp
   1806f31a3:	48 89 58 20          	mov    QWORD PTR [rax+0x20],rbx
   1806f31a7:	48 89 48 08          	mov    QWORD PTR [rax+0x8],rcx
   1806f31ab:	55                   	push   rbp
   1806f31ac:	56                   	push   rsi
   1806f31ad:	57                   	push   rdi
   1806f31ae:	41 54                	push   r12
   1806f31b0:	41 55                	push   r13
   1806f31b2:	41 56                	push   r14
   1806f31b4:	41 57                	push   r15
   1806f31b6:	48 83 ec 60          	sub    rsp,0x60
   1806f31ba:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
   1806f31bd:	4d 85 c0             	test   r8,r8
   1806f31c0:	4c 8b e9             	mov    r13,rcx
   1806f31c3:	4d 8b e1             	mov    r12,r9
   1806f31c6:	4d 0f 45 e8          	cmovne r13,r8
   1806f31ca:	48 85 db             	test   rbx,rbx
   1806f31cd:	0f 84 38 03 00 00    	je     0x1806f350b
   1806f31d3:	41 8b 39             	mov    edi,DWORD PTR [r9]
   1806f31d6:	48 8d 50 10          	lea    rdx,[rax+0x10]
   1806f31da:	4d 85 ed             	test   r13,r13
   1806f31dd:	48 89 58 18          	mov    QWORD PTR [rax+0x18],rbx
   1806f31e1:	49 8b ed             	mov    rbp,r13
   1806f31e4:	48 89 58 10          	mov    QWORD PTR [rax+0x10],rbx
   1806f31e8:	48 0f 44 e9          	cmove  rbp,rcx
   1806f31ec:	48 8b cd             	mov    rcx,rbp
   1806f31ef:	e8 1c b3 ff ff       	call   0x1806ee510
   1806f31f4:	84 c0                	test   al,al
   1806f31f6:	0f 85 0f 03 00 00    	jne    0x1806f350b
   1806f31fc:	41 be 40 00 00 00    	mov    r14d,0x40
   1806f3202:	41 8b ce             	mov    ecx,r14d
   1806f3205:	e8 86 5d 98 01       	call   0x182078f90
   1806f320a:	48 8b f0             	mov    rsi,rax
   1806f320d:	48 85 c0             	test   rax,rax
   1806f3210:	74 2a                	je     0x1806f323c
   1806f3212:	0f b7 4d 38          	movzx  ecx,WORD PTR [rbp+0x38]
   1806f3216:	0f 57 c0             	xorps  xmm0,xmm0
   1806f3219:	0f 11 40 18          	movups XMMWORD PTR [rax+0x18],xmm0
   1806f321d:	0f 11 40 28          	movups XMMWORD PTR [rax+0x28],xmm0
   1806f3221:	66 c7 40 38 ff ff    	mov    WORD PTR [rax+0x38],0xffff
   1806f3227:	89 78 14             	mov    DWORD PTR [rax+0x14],edi
   1806f322a:	33 ff                	xor    edi,edi
   1806f322c:	48 89 78 08          	mov    QWORD PTR [rax+0x8],rdi
   1806f3230:	89 78 10             	mov    DWORD PTR [rax+0x10],edi
   1806f3233:	48 89 18             	mov    QWORD PTR [rax],rbx
   1806f3236:	66 89 48 38          	mov    WORD PTR [rax+0x38],cx
   1806f323a:	eb 06                	jmp    0x1806f3242
   1806f323c:	33 ff                	xor    edi,edi
   1806f323e:	8b f7                	mov    esi,edi
   1806f3240:	8b c7                	mov    eax,edi
   1806f3242:	44 8b 4b fc          	mov    r9d,DWORD PTR [rbx-0x4]
   1806f3246:	48 8d 4d 18          	lea    rcx,[rbp+0x18]
   1806f324a:	4c 8d 84 24 a8 00 00 	lea    r8,[rsp+0xa8]
   1806f3251:	00 
   1806f3252:	48 89 84 24 a8 00 00 	mov    QWORD PTR [rsp+0xa8],rax
   1806f3259:	00 
   1806f325a:	48 8d 94 24 b0 00 00 	lea    rdx,[rsp+0xb0]
   1806f3261:	00 
   1806f3262:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1806f3267:	e8 e4 f7 fe ff       	call   0x1806e2a50
   1806f326c:	48 85 f6             	test   rsi,rsi
   1806f326f:	0f 84 96 02 00 00    	je     0x1806f350b
   1806f3275:	49 8b 44 24 08       	mov    rax,QWORD PTR [r12+0x8]
   1806f327a:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
   1806f327e:	48 2b 08             	sub    rcx,QWORD PTR [rax]
   1806f3281:	48 c1 f9 04          	sar    rcx,0x4
   1806f3285:	89 4e 10             	mov    DWORD PTR [rsi+0x10],ecx
   1806f3288:	48 c7 c1 ff ff ff ff 	mov    rcx,0xffffffffffffffff
   1806f328f:	49 8b 44 24 08       	mov    rax,QWORD PTR [r12+0x8]
   1806f3294:	48 8b 58 08          	mov    rbx,QWORD PTR [rax+0x8]
   1806f3298:	48 2b 18             	sub    rbx,QWORD PTR [rax]
   1806f329b:	b8 30 00 00 00       	mov    eax,0x30
   1806f32a0:	48 c1 fb 04          	sar    rbx,0x4
   1806f32a4:	48 f7 e3             	mul    rbx
   1806f32a7:	48 0f 42 c1          	cmovb  rax,rcx
   1806f32ab:	48 8b c8             	mov    rcx,rax
   1806f32ae:	e8 9d 5d 98 01       	call   0x182079050
   1806f32b3:	48 85 c0             	test   rax,rax
   1806f32b6:	74 20                	je     0x1806f32d8
   1806f32b8:	48 85 db             	test   rbx,rbx
   1806f32bb:	74 1e                	je     0x1806f32db
   1806f32bd:	48 8d 48 18          	lea    rcx,[rax+0x18]
   1806f32c1:	48 89 79 e8          	mov    QWORD PTR [rcx-0x18],rdi
   1806f32c5:	48 89 79 f8          	mov    QWORD PTR [rcx-0x8],rdi
   1806f32c9:	48 89 39             	mov    QWORD PTR [rcx],rdi
   1806f32cc:	48 8d 49 30          	lea    rcx,[rcx+0x30]
   1806f32d0:	48 83 eb 01          	sub    rbx,0x1
   1806f32d4:	75 eb                	jne    0x1806f32c1
   1806f32d6:	eb 03                	jmp    0x1806f32db
   1806f32d8:	48 8b c7             	mov    rax,rdi
   1806f32db:	48 89 46 08          	mov    QWORD PTR [rsi+0x8],rax
   1806f32df:	8b df                	mov    ebx,edi
   1806f32e1:	49 8b 44 24 08       	mov    rax,QWORD PTR [r12+0x8]
   1806f32e6:	41 ba 01 00 00 00    	mov    r10d,0x1
   1806f32ec:	4c 8b 38             	mov    r15,QWORD PTR [rax]
   1806f32ef:	48 8b 68 08          	mov    rbp,QWORD PTR [rax+0x8]
   1806f32f3:	4c 3b fd             	cmp    r15,rbp
   1806f32f6:	0f 84 5b 01 00 00    	je     0x1806f3457
   1806f32fc:	48 8b cf             	mov    rcx,rdi
   1806f32ff:	90                   	nop
   1806f3300:	49 8b 07             	mov    rax,QWORD PTR [r15]
   1806f3303:	4c 8b 76 08          	mov    r14,QWORD PTR [rsi+0x8]
   1806f3307:	4c 03 f1             	add    r14,rcx
   1806f330a:	48 83 c1 30          	add    rcx,0x30
   1806f330e:	48 89 8c 24 b0 00 00 	mov    QWORD PTR [rsp+0xb0],rcx
   1806f3315:	00 
   1806f3316:	49 8b d6             	mov    rdx,r14
   1806f3319:	48 8d 0d 86 dc 2c 02 	lea    rcx,[rip+0x22cdc86]        # 0x1829c0fa6
   1806f3320:	49 89 06             	mov    QWORD PTR [r14],rax
   1806f3323:	41 89 7e 08          	mov    DWORD PTR [r14+0x8],edi
   1806f3327:	f2 0f 10 05 81 59 2d 	movsd  xmm0,QWORD PTR [rip+0x22d5981]        # 0x1829c8cb0
   1806f332e:	02 
   1806f332f:	f2 41 0f 11 46 20    	movsd  QWORD PTR [r14+0x20],xmm0
   1806f3335:	8b 05 7d 59 2d 02    	mov    eax,DWORD PTR [rip+0x22d597d]        # 0x1829c8cb8
   1806f333b:	41 89 46 28          	mov    DWORD PTR [r14+0x28],eax
   1806f333f:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   1806f3342:	4d 8b 4d 08          	mov    r9,QWORD PTR [r13+0x8]
   1806f3346:	48 85 c0             	test   rax,rax
   1806f3349:	4d 8b 47 08          	mov    r8,QWORD PTR [r15+0x8]
   1806f334d:	48 0f 45 c8          	cmovne rcx,rax
   1806f3351:	48 89 4c 24 20       	mov    QWORD PTR [rsp+0x20],rcx
   1806f3356:	48 8b 8c 24 a0 00 00 	mov    rcx,QWORD PTR [rsp+0xa0]
   1806f335d:	00 
   1806f335e:	e8 6d 11 00 00       	call   0x1806f44d0
   1806f3363:	48 85 c0             	test   rax,rax
   1806f3366:	0f 84 9f 01 00 00    	je     0x1806f350b
   1806f336c:	8b 05 8e 88 eb 03    	mov    eax,DWORD PTR [rip+0x3eb888e]        # 0x1845abc00
   1806f3372:	65 48 8b 14 25 58 00 	mov    rdx,QWORD PTR gs:0x58
   1806f3379:	00 00 
   1806f337b:	b9 48 4b 00 00       	mov    ecx,0x4b48
   1806f3380:	48 8b 04 c2          	mov    rax,QWORD PTR [rdx+rax*8]
   1806f3384:	8b 04 01             	mov    eax,DWORD PTR [rcx+rax*1]
   1806f3387:	39 05 c7 77 54 03    	cmp    DWORD PTR [rip+0x35477c7],eax        # 0x183c3ab54
   1806f338d:	0f 8f 92 01 00 00    	jg     0x1806f3525
   1806f3393:	49 8b 06             	mov    rax,QWORD PTR [r14]
   1806f3396:	4c 8d 05 5b 72 00 03 	lea    r8,[rip+0x300725b]        # 0x1836fa5f8
   1806f339d:	48 8d 94 24 a8 00 00 	lea    rdx,[rsp+0xa8]
   1806f33a4:	00 
   1806f33a5:	48 89 84 24 a8 00 00 	mov    QWORD PTR [rsp+0xa8],rax
   1806f33ac:	00 
   1806f33ad:	48 8d 0d 44 72 00 03 	lea    rcx,[rip+0x3007244]        # 0x1836fa5f8
   1806f33b4:	e8 17 fb fe ff       	call   0x1806e2ed0
   1806f33b9:	83 f8 ff             	cmp    eax,0xffffffff
   1806f33bc:	74 3a                	je     0x1806f33f8
   1806f33be:	f7 05 3c 72 00 03 ff 	test   DWORD PTR [rip+0x300723c],0x7fffffff        # 0x1836fa604
   1806f33c5:	ff ff 7f 
   1806f33c8:	48 8b 0d 39 72 00 03 	mov    rcx,QWORD PTR [rip+0x3007239]        # 0x1836fa608
   1806f33cf:	48 98                	cdqe
   1806f33d1:	48 0f 44 cf          	cmove  rcx,rdi
   1806f33d5:	48 c1 e0 05          	shl    rax,0x5
   1806f33d9:	48 83 c0 18          	add    rax,0x18
   1806f33dd:	48 03 c1             	add    rax,rcx
   1806f33e0:	74 16                	je     0x1806f33f8
   1806f33e2:	8b 00                	mov    eax,DWORD PTR [rax]
   1806f33e4:	a8 04                	test   al,0x4
   1806f33e6:	74 07                	je     0x1806f33ef
   1806f33e8:	ba 03 00 00 00       	mov    edx,0x3
   1806f33ed:	eb 0b                	jmp    0x1806f33fa
   1806f33ef:	ba 02 00 00 00       	mov    edx,0x2
   1806f33f4:	a8 02                	test   al,0x2
   1806f33f6:	75 02                	jne    0x1806f33fa
   1806f33f8:	8b d7                	mov    edx,edi
   1806f33fa:	8b cb                	mov    ecx,ebx
   1806f33fc:	41 ba 01 00 00 00    	mov    r10d,0x1
   1806f3402:	85 db                	test   ebx,ebx
   1806f3404:	74 34                	je     0x1806f343a
   1806f3406:	41 2b ca             	sub    ecx,r10d
   1806f3409:	74 1e                	je     0x1806f3429
   1806f340b:	41 2b ca             	sub    ecx,r10d
   1806f340e:	74 0c                	je     0x1806f341c
   1806f3410:	41 3b ca             	cmp    ecx,r10d
   1806f3413:	75 27                	jne    0x1806f343c
   1806f3415:	bb 03 00 00 00       	mov    ebx,0x3
   1806f341a:	eb 20                	jmp    0x1806f343c
   1806f341c:	83 fa 03             	cmp    edx,0x3
   1806f341f:	8b df                	mov    ebx,edi
   1806f3421:	0f 94 c3             	sete   bl
   1806f3424:	83 c3 02             	add    ebx,0x2
   1806f3427:	eb 13                	jmp    0x1806f343c
   1806f3429:	8d 42 fe             	lea    eax,[rdx-0x2]
   1806f342c:	bb 03 00 00 00       	mov    ebx,0x3
   1806f3431:	83 f8 01             	cmp    eax,0x1
   1806f3434:	41 0f 47 da          	cmova  ebx,r10d
   1806f3438:	eb 02                	jmp    0x1806f343c
   1806f343a:	8b da                	mov    ebx,edx
   1806f343c:	48 8b 8c 24 b0 00 00 	mov    rcx,QWORD PTR [rsp+0xb0]
   1806f3443:	00 
   1806f3444:	49 83 c7 10          	add    r15,0x10
   1806f3448:	4c 3b fd             	cmp    r15,rbp
   1806f344b:	0f 85 af fe ff ff    	jne    0x1806f3300
   1806f3451:	41 be 40 00 00 00    	mov    r14d,0x40
   1806f3457:	8b 46 14             	mov    eax,DWORD PTR [rsi+0x14]
   1806f345a:	8b d0                	mov    edx,eax
   1806f345c:	81 e2 e0 00 00 00    	and    edx,0xe0
   1806f3462:	75 1e                	jne    0x1806f3482
   1806f3464:	83 fb 03             	cmp    ebx,0x3
   1806f3467:	75 09                	jne    0x1806f3472
   1806f3469:	b9 20 00 00 00       	mov    ecx,0x20
   1806f346e:	0b c1                	or     eax,ecx
   1806f3470:	eb 1d                	jmp    0x1806f348f
   1806f3472:	83 fb 02             	cmp    ebx,0x2
   1806f3475:	b9 80 00 00 00       	mov    ecx,0x80
   1806f347a:	41 0f 44 ce          	cmove  ecx,r14d
   1806f347e:	0b c1                	or     eax,ecx
   1806f3480:	eb 0d                	jmp    0x1806f348f
   1806f3482:	b9 80 00 00 00       	mov    ecx,0x80
   1806f3487:	3b d1                	cmp    edx,ecx
   1806f3489:	75 07                	jne    0x1806f3492
   1806f348b:	0f ba e8 0d          	bts    eax,0xd
   1806f348f:	89 46 14             	mov    DWORD PTR [rsi+0x14],eax
   1806f3492:	49 8b 4c 24 10       	mov    rcx,QWORD PTR [r12+0x10]
   1806f3497:	0f 57 c0             	xorps  xmm0,xmm0
   1806f349a:	41 0f b7 45 38       	movzx  eax,WORD PTR [r13+0x38]
   1806f349f:	0f 57 c9             	xorps  xmm1,xmm1
   1806f34a2:	0f 11 44 24 30       	movups XMMWORD PTR [rsp+0x30],xmm0
   1806f34a7:	66 89 44 24 50       	mov    WORD PTR [rsp+0x50],ax
   1806f34ac:	4c 8b 49 08          	mov    r9,QWORD PTR [rcx+0x8]
   1806f34b0:	4c 8b 01             	mov    r8,QWORD PTR [rcx]
   1806f34b3:	0f 11 4c 24 40       	movups XMMWORD PTR [rsp+0x40],xmm1
   1806f34b8:	4d 3b c1             	cmp    r8,r9
   1806f34bb:	74 3b                	je     0x1806f34f8
   1806f34bd:	0f 1f 00             	nop    DWORD PTR [rax]
   1806f34c0:	41 8b 00             	mov    eax,DWORD PTR [r8]
   1806f34c3:	83 f8 ff             	cmp    eax,0xffffffff
   1806f34c6:	74 1d                	je     0x1806f34e5
   1806f34c8:	3b 05 8a 77 4d 03    	cmp    eax,DWORD PTR [rip+0x34d778a]        # 0x183bcac58
   1806f34ce:	74 15                	je     0x1806f34e5
   1806f34d0:	0f b7 c8             	movzx  ecx,ax
   1806f34d3:	41 8b c2             	mov    eax,r10d
   1806f34d6:	8b d1                	mov    edx,ecx
   1806f34d8:	83 e1 1f             	and    ecx,0x1f
   1806f34db:	48 c1 ea 05          	shr    rdx,0x5
   1806f34df:	d3 e0                	shl    eax,cl
   1806f34e1:	09 44 94 30          	or     DWORD PTR [rsp+rdx*4+0x30],eax
   1806f34e5:	49 83 c0 04          	add    r8,0x4
   1806f34e9:	4d 3b c1             	cmp    r8,r9
   1806f34ec:	75 d2                	jne    0x1806f34c0
   1806f34ee:	0f 10 4c 24 40       	movups xmm1,XMMWORD PTR [rsp+0x40]
   1806f34f3:	0f 10 44 24 30       	movups xmm0,XMMWORD PTR [rsp+0x30]
   1806f34f8:	8b 44 24 50          	mov    eax,DWORD PTR [rsp+0x50]
   1806f34fc:	0f 11 46 18          	movups XMMWORD PTR [rsi+0x18],xmm0
   1806f3500:	0f 11 4e 28          	movups XMMWORD PTR [rsi+0x28],xmm1
   1806f3504:	89 46 38             	mov    DWORD PTR [rsi+0x38],eax
   1806f3507:	b0 01                	mov    al,0x1
   1806f3509:	eb 02                	jmp    0x1806f350d
   1806f350b:	32 c0                	xor    al,al
   1806f350d:	48 8b 9c 24 b8 00 00 	mov    rbx,QWORD PTR [rsp+0xb8]
   1806f3514:	00 
   1806f3515:	48 83 c4 60          	add    rsp,0x60
   1806f3519:	41 5f                	pop    r15
   1806f351b:	41 5e                	pop    r14
   1806f351d:	41 5d                	pop    r13
   1806f351f:	41 5c                	pop    r12
   1806f3521:	5f                   	pop    rdi
   1806f3522:	5e                   	pop    rsi
   1806f3523:	5d                   	pop    rbp
   1806f3524:	c3                   	ret
   1806f3525:	48 8d 0d 28 76 54 03 	lea    rcx,[rip+0x3547628]        # 0x183c3ab54
   1806f352c:	e8 8b 9d 1d 02       	call   0x1828cd2bc
   1806f3531:	83 3d 1c 76 54 03 ff 	cmp    DWORD PTR [rip+0x354761c],0xffffffff        # 0x183c3ab54
   1806f3538:	0f 85 55 fe ff ff    	jne    0x1806f3393
   1806f353e:	48 c7 c0 ff ff ff ff 	mov    rax,0xffffffffffffffff
   1806f3545:	c6 05 ac 70 00 03 00 	mov    BYTE PTR [rip+0x30070ac],0x0        # 0x1836fa5f8
   1806f354c:	48 8d 0d ad ee 23 02 	lea    rcx,[rip+0x223eead]        # 0x182932400
   1806f3553:	89 05 b7 70 00 03    	mov    DWORD PTR [rip+0x30070b7],eax        # 0x1836fa610
   1806f3559:	89 05 b9 70 00 03    	mov    DWORD PTR [rip+0x30070b9],eax        # 0x1836fa618
   1806f355f:	48 c7 05 96 70 00 03 	mov    QWORD PTR [rip+0x3007096],0x0        # 0x1836fa600
   1806f3566:	00 00 00 00 
   1806f356a:	48 89 3d 97 70 00 03 	mov    QWORD PTR [rip+0x3007097],rdi        # 0x1836fa608
   1806f3571:	89 3d 9d 70 00 03    	mov    DWORD PTR [rip+0x300709d],edi        # 0x1836fa614
   1806f3577:	e8 3c a1 1d 02       	call   0x1828cd6b8
   1806f357c:	48 8d 0d d1 75 54 03 	lea    rcx,[rip+0x35475d1]        # 0x183c3ab54
   1806f3583:	e8 c8 9c 1d 02       	call   0x1828cd250
   1806f3588:	e9 06 fe ff ff       	jmp    0x1806f3393
