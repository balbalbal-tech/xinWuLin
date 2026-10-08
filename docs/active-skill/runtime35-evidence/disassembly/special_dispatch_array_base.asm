
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000709f15 <_ZN8KBuySellD1Ev@@Base+0xdbcb>:
  709f15:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  709f19:	48 83 c0 18          	add    rax,0x18
  709f1d:	ba 20 28 00 00       	mov    edx,0x2820
  709f22:	be 00 00 00 00       	mov    esi,0x0
  709f27:	48 89 c7             	mov    rdi,rax
  709f2a:	e8 39 13 d4 ff       	call   44b268 <memset@plt>
  709f2f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  709f33:	48 8b 15 2e 37 78 01 	mov    rdx,QWORD PTR [rip+0x178372e]        # 1e8d668 <_ZN17KSpecialAttribute15RecoverLifePer8EiP4KNpci@@Base+0x177a070>
  709f3a:	48 89 50 28          	mov    QWORD PTR [rax+0x28],rdx
  709f3e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  709f42:	48 c7 40 30 00 00 00 	mov    QWORD PTR [rax+0x30],0x0
  709f49:	00 
