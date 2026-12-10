
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d4c740 <.text+0xd4b740>:
   180d4c740:	48 8d 05 c1 3f 03 03 	lea    rax,[rip+0x3033fc1]        # 0x183d80708
   180d4c747:	c3                   	ret
   180d4c748:	cc                   	int3
   180d4c749:	cc                   	int3
   180d4c74a:	cc                   	int3
   180d4c74b:	cc                   	int3
   180d4c74c:	cc                   	int3
   180d4c74d:	cc                   	int3
   180d4c74e:	cc                   	int3
   180d4c74f:	cc                   	int3
   180d4c750:	48 8b 81 20 03 00 00 	mov    rax,QWORD PTR [rcx+0x320]
   180d4c757:	f3 0f 10 80 54 03 00 	movss  xmm0,DWORD PTR [rax+0x354]
   180d4c75e:	00 
   180d4c75f:	c3                   	ret
   180d4c760:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   180d4c765:	48 89 6c 24 10       	mov    QWORD PTR [rsp+0x10],rbp
   180d4c76a:	48 89 74 24 18       	mov    QWORD PTR [rsp+0x18],rsi
   180d4c76f:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180d4c774:	41 56                	push   r14
   180d4c776:	48 83 ec 40          	sub    rsp,0x40
   180d4c77a:	48 8b d9             	mov    rbx,rcx
   180d4c77d:	48 c7 81 68 09 00 00 	mov    QWORD PTR [rcx+0x968],0xffffffffffffffff
   180d4c784:	ff ff ff ff 
   180d4c788:	48 83 c1 b8          	add    rcx,0xffffffffffffffb8
   180d4c78c:	49 8b f1             	mov    rsi,r9
   180d4c78f:	41 8b e8             	mov    ebp,r8d
   180d4c792:	44 8b f2             	mov    r14d,edx
   180d4c795:	e8 96 45 93 ff       	call   0x180680d30
   180d4c79a:	33 d2                	xor    edx,edx
   180d4c79c:	48 8b b8 f8 0e 00 00 	mov    rdi,QWORD PTR [rax+0xef8]
   180d4c7a3:	48                   	rex.W
