
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000663124 <_ZN19KNewProtocolProcess20P_ProcessChatChannelEPFbPKviEjjiPhi@@Base+0x7ba0>:
  663124:	55                   	push   rbp
  663125:	48 89 e5             	mov    rbp,rsp
  663128:	48 83 ec 10          	sub    rsp,0x10
  66312c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  663130:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663134:	ba 40 07 00 00       	mov    edx,0x740
  663139:	be 00 00 00 00       	mov    esi,0x0
  66313e:	48 89 c7             	mov    rdi,rax
  663141:	e8 22 81 de ff       	call   44b268 <memset@plt>
  663146:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66314a:	48 8b 15 8f 66 82 01 	mov    rdx,QWORD PTR [rip+0x182668f]        # 1e897e0 <_ZN16KProtocolProcess18C2S_NpcCommandSyncEiPhi@@Base+0x1825c0c>
  663151:	48 89 90 30 02 00 00 	mov    QWORD PTR [rax+0x230],rdx
  663158:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66315c:	48 c7 80 38 02 00 00 	mov    QWORD PTR [rax+0x238],0x0
  663163:	00 00 00 00 
  663167:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66316b:	48 8b 15 ee 78 82 01 	mov    rdx,QWORD PTR [rip+0x18278ee]        # 1e8aa60 <_ZN16KProtocolProcess23C2S_NpcImmedCommandSyncEiPhi@@Base+0x1826d58>
  663172:	48 89 90 40 02 00 00 	mov    QWORD PTR [rax+0x240],rdx
  663179:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66317d:	48 c7 80 48 02 00 00 	mov    QWORD PTR [rax+0x248],0x0
  663184:	00 00 00 00 
  663188:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66318c:	48 8b 15 75 84 82 01 	mov    rdx,QWORD PTR [rip+0x1828475]        # 1e8b608 <_ZN16KProtocolProcess18C2S_PlayerMoveItemEiPhi@@Base+0x182783a>
  663193:	48 89 90 50 02 00 00 	mov    QWORD PTR [rax+0x250],rdx
  66319a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66319e:	48 c7 80 58 02 00 00 	mov    QWORD PTR [rax+0x258],0x0
  6631a5:	00 00 00 00 
  6631a9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6631ad:	48                   	rex.W
  6631ae:	8b                   	.byte 0x8b
  6631af:	15                   	.byte 0x15
