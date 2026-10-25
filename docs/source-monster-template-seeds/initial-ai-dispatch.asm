
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005add51:
  5add51:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5add55:	8b 80 40 18 00 00    	mov    eax,DWORD PTR [rax+0x1840]
  5add5b:	85 c0                	test   eax,eax
  5add5d:	0f 89 e7 02 00 00    	jns    5ae04a
  5add63:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5add67:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5add6d:	85 c0                	test   eax,eax
  5add6f:	0f 88 75 02 00 00    	js     5adfea
  5add75:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5add79:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5add7f:	83 f8 04             	cmp    eax,0x4
  5add82:	0f 8f 62 02 00 00    	jg     5adfea
  5add88:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5add8c:	0f b7 40 7c          	movzx  eax,WORD PTR [rax+0x7c]
  5add90:	98                   	cwde
  5add91:	83 f8 08             	cmp    eax,0x8
  5add94:	0f 87 30 02 00 00    	ja     5adfca
  5add9a:	89 c0                	mov    eax,eax
  5add9c:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  5adda3:	00 
  5adda4:	48 8d 05 45 99 dd 00 	lea    rax,[rip+0xdd9945]        # 13876f0
  5addab:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  5addae:	48 63 d0             	movsxd rdx,eax
  5addb1:	48 8d 05 38 99 dd 00 	lea    rax,[rip+0xdd9938]        # 13876f0
  5addb8:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5addbc:	ff e0                	jmp    rax
  5addbe:	be 01 00 00 00       	mov    esi,0x1
  5addc3:	48 8b 05 fe 06 8e 01 	mov    rax,QWORD PTR [rip+0x18e06fe]        # 1e8e4c8
  5addca:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5addd1:	e8 18 51 f4 ff       	call   4f2eee
  5addd6:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5addda:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5adde1:	ba 01 00 00 00       	mov    edx,0x1
  5adde6:	48 89 c6             	mov    rsi,rax
  5adde9:	48 89 cf             	mov    rdi,rcx
  5addec:	e8 cb d3 fd ff       	call   58b1bc
  5addf1:	e9 f2 01 00 00       	jmp    5adfe8
  5addf6:	be 05 00 00 00       	mov    esi,0x5
  5addfb:	48 8b 05 c6 06 8e 01 	mov    rax,QWORD PTR [rip+0x18e06c6]        # 1e8e4c8
  5ade02:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5ade09:	e8 e0 50 f4 ff       	call   4f2eee
  5ade0e:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ade12:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5ade19:	ba 01 00 00 00       	mov    edx,0x1
  5ade1e:	48 89 c6             	mov    rsi,rax
  5ade21:	48 89 cf             	mov    rdi,rcx
  5ade24:	e8 93 d3 fd ff       	call   58b1bc
  5ade29:	e9 ba 01 00 00       	jmp    5adfe8
  5ade2e:	be 06 00 00 00       	mov    esi,0x6
  5ade33:	48 8b 05 8e 06 8e 01 	mov    rax,QWORD PTR [rip+0x18e068e]        # 1e8e4c8
  5ade3a:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5ade41:	e8 a8 50 f4 ff       	call   4f2eee
  5ade46:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ade4a:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5ade51:	ba 01 00 00 00       	mov    edx,0x1
  5ade56:	48 89 c6             	mov    rsi,rax
  5ade59:	48 89 cf             	mov    rdi,rcx
  5ade5c:	e8 5b d3 fd ff       	call   58b1bc
  5ade61:	e9 82 01 00 00       	jmp    5adfe8
  5ade66:	be 04 00 00 00       	mov    esi,0x4
  5ade6b:	48 8b 05 56 06 8e 01 	mov    rax,QWORD PTR [rip+0x18e0656]        # 1e8e4c8
  5ade72:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5ade79:	e8 70 50 f4 ff       	call   4f2eee
  5ade7e:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ade82:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5ade89:	ba 01 00 00 00       	mov    edx,0x1
  5ade8e:	48 89 c6             	mov    rsi,rax
  5ade91:	48 89 cf             	mov    rdi,rcx
  5ade94:	e8 23 d3 fd ff       	call   58b1bc
  5ade99:	e9 4a 01 00 00       	jmp    5adfe8
  5ade9e:	be 03 00 00 00       	mov    esi,0x3
  5adea3:	48 8b 05 1e 06 8e 01 	mov    rax,QWORD PTR [rip+0x18e061e]        # 1e8e4c8
  5adeaa:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5adeb1:	e8 38 50 f4 ff       	call   4f2eee
  5adeb6:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5adeba:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5adec1:	ba 01 00 00 00       	mov    edx,0x1
  5adec6:	48 89 c6             	mov    rsi,rax
  5adec9:	48 89 cf             	mov    rdi,rcx
  5adecc:	e8 eb d2 fd ff       	call   58b1bc
  5aded1:	e9 12 01 00 00       	jmp    5adfe8
  5aded6:	be 07 00 00 00       	mov    esi,0x7
  5adedb:	48 8b 05 e6 05 8e 01 	mov    rax,QWORD PTR [rip+0x18e05e6]        # 1e8e4c8
  5adee2:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5adee9:	e8 00 50 f4 ff       	call   4f2eee
  5adeee:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5adef2:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5adef9:	ba 01 00 00 00       	mov    edx,0x1
  5adefe:	48 89 c6             	mov    rsi,rax
  5adf01:	48 89 cf             	mov    rdi,rcx
  5adf04:	e8 b3 d2 fd ff       	call   58b1bc
  5adf09:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adf0d:	c6 80 f2 18 00 00 01 	mov    BYTE PTR [rax+0x18f2],0x1
  5adf14:	e9 cf 00 00 00       	jmp    5adfe8
  5adf19:	be 0a 00 00 00       	mov    esi,0xa
  5adf1e:	48 8b 05 a3 05 8e 01 	mov    rax,QWORD PTR [rip+0x18e05a3]        # 1e8e4c8
  5adf25:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5adf2c:	e8 bd 4f f4 ff       	call   4f2eee
  5adf31:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5adf35:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5adf3c:	ba 01 00 00 00       	mov    edx,0x1
  5adf41:	48 89 c6             	mov    rsi,rax
  5adf44:	48 89 cf             	mov    rdi,rcx
  5adf47:	e8 70 d2 fd ff       	call   58b1bc
  5adf4c:	e9 97 00 00 00       	jmp    5adfe8
  5adf51:	bf 88 00 00 00       	mov    edi,0x88
  5adf56:	e8 a5 70 da 00       	call   1355000
  5adf5b:	48 89 c3             	mov    rbx,rax
  5adf5e:	48 89 d8             	mov    rax,rbx
  5adf61:	48 89 c7             	mov    rdi,rax
  5adf64:	e8 ad 97 02 00       	call   5d7716
  5adf69:	eb 1c                	jmp    5adf87
  5adf6b:	41 89 d4             	mov    r12d,edx
  5adf6e:	49 89 c5             	mov    r13,rax
  5adf71:	48 89 df             	mov    rdi,rbx
  5adf74:	e8 47 64 da 00       	call   13543c0
  5adf79:	4c 89 e8             	mov    rax,r13
  5adf7c:	49 63 d4             	movsxd rdx,r12d
  5adf7f:	48 89 c7             	mov    rdi,rax
  5adf82:	e8 a1 d8 e9 ff       	call   44b828
  5adf87:	48 89 da             	mov    rdx,rbx
  5adf8a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adf8e:	48 89 90 28 1a 00 00 	mov    QWORD PTR [rax+0x1a28],rdx
  5adf95:	be 16 00 00 00       	mov    esi,0x16
  5adf9a:	48 8b 05 27 05 8e 01 	mov    rax,QWORD PTR [rip+0x18e0527]        # 1e8e4c8
  5adfa1:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5adfa8:	e8 41 4f f4 ff       	call   4f2eee
  5adfad:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5adfb1:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5adfb8:	ba 01 00 00 00       	mov    edx,0x1
  5adfbd:	48 89 c6             	mov    rsi,rax
  5adfc0:	48 89 cf             	mov    rdi,rcx
  5adfc3:	e8 f4 d1 fd ff       	call   58b1bc
  5adfc8:	eb 1e                	jmp    5adfe8
  5adfca:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adfce:	48 05 f8 0e 00 00    	add    rax,0xef8
  5adfd4:	ba 01 00 00 00       	mov    edx,0x1
  5adfd9:	be 00 00 00 00       	mov    esi,0x0
  5adfde:	48 89 c7             	mov    rdi,rax
  5adfe1:	e8 d6 d1 fd ff       	call   58b1bc
  5adfe6:	eb 62                	jmp    5ae04a
  5adfe8:	eb 60                	jmp    5ae04a
  5adfea:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adfee:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5adff4:	83 f8 06             	cmp    eax,0x6
  5adff7:	75 35                	jne    5ae02e
  5adff9:	be 00 00 00 00       	mov    esi,0x0
  5adffe:	48 8b 05 c3 04 8e 01 	mov    rax,QWORD PTR [rip+0x18e04c3]        # 1e8e4c8
  5ae005:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  5ae00c:	e8 dd 4e f4 ff       	call   4f2eee
  5ae011:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ae015:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  5ae01c:	ba 01 00 00 00       	mov    edx,0x1
  5ae021:	48 89 c6             	mov    rsi,rax
  5ae024:	48 89 cf             	mov    rdi,rcx
  5ae027:	e8 90 d1 fd ff       	call   58b1bc
  5ae02c:	eb 1c                	jmp    5ae04a
  5ae02e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae032:	48 05 f8 0e 00 00    	add    rax,0xef8
  5ae038:	ba 01 00 00 00       	mov    edx,0x1
  5ae03d:	be 00 00 00 00       	mov    esi,0x0
  5ae042:	48 89 c7             	mov    rdi,rax
  5ae045:	e8 72 d1 fd ff       	call   58b1bc
