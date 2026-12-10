
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001806edc90 <.text+0x6ecc90>:
   1806edc90:	48 89 74 24 20       	mov    QWORD PTR [rsp+0x20],rsi
   1806edc95:	57                   	push   rdi
   1806edc96:	48 83 ec 20          	sub    rsp,0x20
   1806edc9a:	48 8b 02             	mov    rax,QWORD PTR [rdx]
   1806edc9d:	49 8b f0             	mov    rsi,r8
   1806edca0:	4c 8d 44 24 38       	lea    r8,[rsp+0x38]
   1806edca5:	48 89 44 24 38       	mov    QWORD PTR [rsp+0x38],rax
   1806edcaa:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   1806edcaf:	48 8b f9             	mov    rdi,rcx
   1806edcb2:	e8 89 96 f0 ff       	call   0x1805f7340
   1806edcb7:	48 8b cf             	mov    rcx,rdi
   1806edcba:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   1806edcbd:	48 89 16             	mov    QWORD PTR [rsi],rdx
   1806edcc0:	48 89 54 24 38       	mov    QWORD PTR [rsp+0x38],rdx
   1806edcc5:	48 8d 54 24 38       	lea    rdx,[rsp+0x38]
   1806edcca:	e8 41 fe ff ff       	call   0x1806edb10
   1806edccf:	48 85 c0             	test   rax,rax
   1806edcd2:	75 53                	jne    0x1806edd27
   1806edcd4:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   1806edcd7:	48 8b 4f 10          	mov    rcx,QWORD PTR [rdi+0x10]
   1806edcdb:	48 85 c0             	test   rax,rax

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001806edcde <.text+0x6eccde>:
   1806edcde:	48 89 5c 24 30       	mov    QWORD PTR [rsp+0x30],rbx
   1806edce3:	48 8d 1d bc 32 2d 02 	lea    rbx,[rip+0x22d32bc]        # 0x1829c0fa6
   1806edcea:	48 0f 45 d8          	cmovne rbx,rax
   1806edcee:	e8 bd ff dc 01       	call   0x1824bdcb0
   1806edcf3:	4c 8b c3             	mov    r8,rbx
   1806edcf6:	48 8d 0d 1b 24 43 02 	lea    rcx,[rip+0x243241b]        # 0x182b20118
   1806edcfd:	48 8b d0             	mov    rdx,rax
   1806edd00:	ff 15 4a 56 2b 02    	call   QWORD PTR [rip+0x22b564a]        # 0x1829a3350
   1806edd06:	48 8b 05 cb 48 54 03 	mov    rax,QWORD PTR [rip+0x35448cb]        # 0x183c325d8
   1806edd0d:	48 8d 54 24 38       	lea    rdx,[rsp+0x38]
   1806edd12:	48 8b cf             	mov    rcx,rdi
   1806edd15:	48 89 06             	mov    QWORD PTR [rsi],rax
   1806edd18:	48 89 44 24 38       	mov    QWORD PTR [rsp+0x38],rax
   1806edd1d:	e8 ee fd ff ff       	call   0x1806edb10
   1806edd22:	48 8b 5c 24 30       	mov    rbx,QWORD PTR [rsp+0x30]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001806edd27 <.text+0x6ecd27>:
   1806edd27:	48 8b 74 24 48       	mov    rsi,QWORD PTR [rsp+0x48]
   1806edd2c:	48 83 c4 20          	add    rsp,0x20
   1806edd30:	5f                   	pop    rdi
   1806edd31:	c3                   	ret
