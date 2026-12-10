
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807d8950 <.text+0x7d7950>:
   1807d8950:	40 53                	rex push rbx
   1807d8952:	48 83 ec 20          	sub    rsp,0x20
   1807d8956:	48 8d 05 b3 98 32 02 	lea    rax,[rip+0x23298b3]        # 0x182b02210
   1807d895d:	48 8b d9             	mov    rbx,rcx
   1807d8960:	48 89 01             	mov    QWORD PTR [rcx],rax
   1807d8963:	f6 c2 01             	test   dl,0x1
   1807d8966:	74 0a                	je     0x1807d8972
   1807d8968:	ba 38 00 00 00       	mov    edx,0x38
   1807d896d:	e8 9e 06 8a 01       	call   0x182079010
   1807d8972:	48 8b c3             	mov    rax,rbx
   1807d8975:	48 83 c4 20          	add    rsp,0x20
   1807d8979:	5b                   	pop    rbx
   1807d897a:	c3                   	ret
