
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180096410 <.text+0x95410>:
   180096410:	4c 8b dc             	mov    r11,rsp
   180096413:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   18009641a:	f3 0f 10 15 e2 0e 94 	movss  xmm2,DWORD PTR [rip+0x2940ee2]        # 0x1829d7304
   180096421:	02 
   180096422:	48 8d 15 37 c6 aa 02 	lea    rdx,[rip+0x2aac637]        # 0x182b42a60
   180096429:	33 c0                	xor    eax,eax
   18009642b:	48 8d 0d 96 c3 bc 03 	lea    rcx,[rip+0x3bcc396]        # 0x183c627c8
   180096432:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   180096436:	0f 57 c0             	xorps  xmm0,xmm0
   180096439:	66 89 44 24 34       	mov    WORD PTR [rsp+0x34],ax
   18009643e:	0f 57 c9             	xorps  xmm1,xmm1
   180096441:	88 44 24 36          	mov    BYTE PTR [rsp+0x36],al
   180096445:	41 b9 00 20 08 00    	mov    r9d,0x82000
   18009644b:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   180096450:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   180096455:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   18009645a:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   18009645e:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   180096462:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   180096466:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   18009646a:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   18009646e:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   180096472:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   180096476:	b8 09 00 00 00       	mov    eax,0x9
   18009647b:	66 41 89 43 d8       	mov    WORD PTR [r11-0x28],ax
   180096480:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   180096485:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   18009648a:	48 8d 05 8f c5 aa 02 	lea    rax,[rip+0x2aac58f]        # 0x182b42a20
   180096491:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180096496:	e8 35 50 1b 00       	call   0x18024b4d0
   18009649b:	48 8d 0d 9e e8 89 02 	lea    rcx,[rip+0x289e89e]        # 0x182934d40
   1800964a2:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   1800964a9:	e9 0a 72 83 02       	jmp    0x1828cd6b8
