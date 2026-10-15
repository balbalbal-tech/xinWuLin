
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006bdf70 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x1418e>:
  6bdf70:	89 10                	mov    DWORD PTR [rax],edx
  6bdf72:	c9                   	leave
  6bdf73:	c3                   	ret
  6bdf74:	55                   	push   rbp
  6bdf75:	48 89 e5             	mov    rbp,rsp
  6bdf78:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6bdf7c:	48 b8 66 66 66 66 66 	movabs rax,0x666666666666666
  6bdf83:	66 66 06 
  6bdf86:	c9                   	leave
  6bdf87:	c3                   	ret
  6bdf88:	55                   	push   rbp
  6bdf89:	48 89 e5             	mov    rbp,rsp
  6bdf8c:	41 54                	push   r12
  6bdf8e:	53                   	push   rbx
  6bdf8f:	48 83 ec 10          	sub    rsp,0x10
  6bdf93:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6bdf97:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6bdf9b:	48 89 c7             	mov    rdi,rax
  6bdf9e:	e8 67 c7 00 00       	call   6ca70a <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x400>
  6bdfa3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6bdfa7:	48 83 c0 68          	add    rax,0x68
  6bdfab:	48 89 c7             	mov    rdi,rax
  6bdfae:	e8 79 dc 60 00       	call   ccbc2c <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x2bd3e>
  6bdfb3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6bdfb7:	48 05 98 00 00 00    	add    rax,0x98
  6bdfbd:	48 89 c7             	mov    rdi,rax
  6bdfc0:	e8 43 cb 00 00       	call   6cab08 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7fe>
  6bdfc5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6bdfc9:	48 05 08 01 00 00    	add    rax,0x108
  6bdfcf:	48 89 c7             	mov    rdi,rax
  6bdfd2:	e8 e7 5e e3 ff       	call   4f3ebe <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xb18>
  6bdfd7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6bdfdb:	48 05 38 01 00 00    	add    rax,0x138
  6bdfe1:	48 89 c7             	mov    rdi,rax
  6bdfe4:	e8 a3 c8 00 00       	call   6ca88c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x582>
  6bdfe9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6bdfed:	48 05 68 01 00 00    	add    rax,0x168
  6bdff3:	48 89 c7             	mov    rdi,rax
  6bdff6:	e8 c3 5e e3 ff       	call   4f3ebe <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xb18>
  6bdffb:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6bdfff:	48                   	rex.W
