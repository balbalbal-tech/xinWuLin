
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f98ad8 <lua_dostring@@Base+0xf198>:
  f98ad8:	55                   	push   %rbp
  f98ad9:	48 89 e5             	mov    %rsp,%rbp
  f98adc:	48 81 ec 30 09 00 00 	sub    $0x930,%rsp
  f98ae3:	48 89 bd d8 f6 ff ff 	mov    %rdi,-0x928(%rbp)
  f98aea:	48 8b 85 d8 f6 ff ff 	mov    -0x928(%rbp),%rax
  f98af1:	b9 00 00 00 00       	mov    $0x0,%ecx
  f98af6:	48 8d 15 cf 7e 5e 00 	lea    0x5e7ecf(%rip),%rdx        # 15809cc <luaO_nilobject@@Base+0x155c>
  f98afd:	be 01 00 00 00       	mov    $0x1,%esi
  f98b02:	48 89 c7             	mov    %rax,%rdi
  f98b05:	e8 16 6f 00 00       	call   f9fa20 <lua_dostring@@Base+0x160e0>
  f98b0a:	48 89 45 f0          	mov    %rax,-0x10(%rbp)
  f98b0e:	48 83 7d f0 00       	cmpq   $0x0,-0x10(%rbp)
  f98b13:	75 20                	jne    f98b35 <lua_dostring@@Base+0xf1f5>
  f98b15:	48 8b 85 d8 f6 ff ff 	mov    -0x928(%rbp),%rax
  f98b1c:	48 8d 35 ac 7e 5e 00 	lea    0x5e7eac(%rip),%rsi        # 15809cf <luaO_nilobject@@Base+0x155f>
  f98b23:	48 89 c7             	mov    %rax,%rdi
  f98b26:	e8 0d 0f ff ff       	call   f89a38 <lua_dostring@@Base+0xf8>
  f98b2b:	b8 01 00 00 00       	mov    $0x1,%eax
  f98b30:	e9 97 00 00 00       	jmp    f98bcc <lua_dostring@@Base+0xf28c>
  f98b35:	48 8d 85 e8 f6 ff ff 	lea    -0x918(%rbp),%rax
  f98b3c:	48 89 c7             	mov    %rax,%rdi
  f98b3f:	e8 94 2e 4b ff       	call   44b9d8 <time@plt>
  f98b44:	48 8d 85 e8 f6 ff ff 	lea    -0x918(%rbp),%rax
  f98b4b:	48 89 c7             	mov    %rax,%rdi
  f98b4e:	e8 15 2d 4b ff       	call   44b868 <localtime@plt>
  f98b53:	48 89 45 f8          	mov    %rax,-0x8(%rbp)
  f98b57:	48 8d 8d f0 f6 ff ff 	lea    -0x910(%rbp),%rcx
  f98b5e:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  f98b62:	ba 00 08 00 00       	mov    $0x800,%edx
  f98b67:	48 89 ce             	mov    %rcx,%rsi
  f98b6a:	48 89 c7             	mov    %rax,%rdi
  f98b6d:	e8 17 fe ff ff       	call   f98989 <lua_dostring@@Base+0xf049>
  f98b72:	48 8b 4d f8          	mov    -0x8(%rbp),%rcx
  f98b76:	48 8d 95 f0 f6 ff ff 	lea    -0x910(%rbp),%rdx
  f98b7d:	48 8d 85 f0 fe ff ff 	lea    -0x110(%rbp),%rax
  f98b84:	be 00 01 00 00       	mov    $0x100,%esi
  f98b89:	48 89 c7             	mov    %rax,%rdi
  f98b8c:	e8 a7 31 4b ff       	call   44bd38 <strftime@plt>
  f98b91:	48 85 c0             	test   %rax,%rax
  f98b94:	74 1b                	je     f98bb1 <lua_dostring@@Base+0xf271>
  f98b96:	48 8d 95 f0 fe ff ff 	lea    -0x110(%rbp),%rdx
  f98b9d:	48 8b 85 d8 f6 ff ff 	mov    -0x928(%rbp),%rax
  f98ba4:	48 89 d6             	mov    %rdx,%rsi
  f98ba7:	48 89 c7             	mov    %rax,%rdi
  f98baa:	e8 3d cf fe ff       	call   f85aec <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41a8>
  f98baf:	eb 16                	jmp    f98bc7 <lua_dostring@@Base+0xf287>
  f98bb1:	48 8b 85 d8 f6 ff ff 	mov    -0x928(%rbp),%rax
  f98bb8:	48 8d 35 10 7e 5e 00 	lea    0x5e7e10(%rip),%rsi        # 15809cf <luaO_nilobject@@Base+0x155f>
  f98bbf:	48 89 c7             	mov    %rax,%rdi
  f98bc2:	e8 71 0e ff ff       	call   f89a38 <lua_dostring@@Base+0xf8>
  f98bc7:	b8 01 00 00 00       	mov    $0x1,%eax
  f98bcc:	c9                   	leave
  f98bcd:	c3                   	ret
