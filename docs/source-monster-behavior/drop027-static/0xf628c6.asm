
cloudlane-task-native-inventory/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000f628c6:
  f628c6:	55                   	push   rbp
  f628c7:	48 89 e5             	mov    rbp,rsp
  f628ca:	89 7d fc             	mov    DWORD PTR [rbp-0x4],edi
  f628cd:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  f628d1:	74 29                	je     f628fc
  f628d3:	8b 05 c7 a4 f3 00    	mov    eax,DWORD PTR [rip+0xf3a4c7]        # 1e9cda0
  f628d9:	69 c0 25 0f 00 00    	imul   eax,eax,0xf25
  f628df:	05 85 73 00 00       	add    eax,0x7385
  f628e4:	89 05 b6 a4 f3 00    	mov    DWORD PTR [rip+0xf3a4b6],eax        # 1e9cda0
  f628ea:	8b 05 b0 a4 f3 00    	mov    eax,DWORD PTR [rip+0xf3a4b0]        # 1e9cda0
  f628f0:	ba 00 00 00 00       	mov    edx,0x0
  f628f5:	f7 75 fc             	div    DWORD PTR [rbp-0x4]
  f628f8:	89 d0                	mov    eax,edx
  f628fa:	eb 05                	jmp    f62901
  f628fc:	b8 00 00 00 00       	mov    eax,0x0
  f62901:	c9                   	leave
  f62902:	c3                   	ret
